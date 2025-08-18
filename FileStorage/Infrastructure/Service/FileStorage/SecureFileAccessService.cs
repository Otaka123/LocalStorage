//using Common.Application.Contracts.interfaces;
//using FileStorage.Application.Common.Extenions;
//using FileStorage.Application.Contracts.DTOs;
//using FileStorage.Application.Contracts.DTOs.File.Access;
//using FileStorage.Application.Contracts.DTOs.Files;
//using FileStorage.Application.Contracts.DTOs.Files.permission;
//using FileStorage.Application.Contracts.Enum;
//using FileStorage.Application.Contracts.Interfaces.Services.File;
//using FileStorage.Application.Domain;
//using FileStorage.Infrastructure.Persistence;
//using FileStorage.Infrastructure.Persistence.Dispose;
//using FileStorage.Infrastructure.Settings.Storage;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Options;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Security.Cryptography;
//using System.Text;
//using System.Threading.Tasks;
//namespace FileStorage.Infrastructure.Service.FileStorage
//{
//    public class SecureFileAccessService : ISecureFileAccessService
//    {
//        private const int BufferSize = 81920;
//        private readonly FileDbContext _dbContext;
//        private readonly IAppLogger<SecureFileAccessService> _logger;
//        private readonly FileStorageSettings _storageSettings;
//        private readonly byte[] _signingKey;

//        public SecureFileAccessService(
//            FileDbContext dbContext,
//            IAppLogger<SecureFileAccessService> logger,
//            IOptions<FileStorageSettings> storageSettings)
//        {
//            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
//            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
//            _storageSettings = storageSettings?.Value ?? throw new ArgumentNullException(nameof(storageSettings));
//            _signingKey = Encoding.UTF8.GetBytes(_storageSettings.SecretKey);
//        }

//        public async Task<RequestResponse<FileAccessResult>> GetFileWithAccessAsync(
//            string fileId,
//            string? authToken = null,
//            CancellationToken cancellationToken = default)
//        {
//            try
//            {
//                // 1. التحقق من وجود الملف
//                var fileEntity = await _dbContext.Files
//                    .FirstOrDefaultAsync(f => f.FileId == fileId, cancellationToken);

//                if (fileEntity == null)
//                    return RequestResponse<FileAccessResult>.NotFound("File not found");

//                // 2. التحقق من صلاحيات الوصول
//                var hasAccess = await VerifyFileAccessAsync(fileId, authToken);
//                if (!hasAccess)
//                {
//                    _logger.LogWarning("Unauthorized access attempt for file {FileId}", fileId);
//                    return RequestResponse<FileAccessResult>.Unauthorized("Access to this file is restricted");
//                }

//                // 3. الحصول على المسار الكامل للملف
//                var fullPath = Path.Combine(_storageSettings.RootPath, fileEntity.FilePath);

//                if (!File.Exists(fullPath))
//                    return RequestResponse<FileAccessResult>.NotFound("Physical file not found");

//                // 4. إنشاء تيار الملف مع التحكم في الوصول
//                var stream = new ControlledAccessFileStream(
//                    fullPath,
//                    FileMode.Open,
//                    FileAccess.Read,
//                    FileShare.Read,
//                    BufferSize,
//                    FileOptions.Asynchronous,
//                    () => LogFileAccess(fileId, authToken));

//                // 5. إعداد بيانات التعريف
//                var metadata = new Dictionary<string, object>
//                {
//                    ["FileType"] = fileEntity.ContentType,
//                    ["UploadDate"] = fileEntity.UploadDate.ToString("u"),
//                    ["OriginalFileName"] = fileEntity.OriginalFileName,
//                    ["AccessToken"] = GenerateAccessToken(fileId, TimeSpan.FromHours(1)) // إنشاء token جديد
//                };

//                var result = new FileAccessResult
//                {
//                    FileId = fileId,
//                    FileStream = stream,
//                    ContentType = fileEntity.ContentType,
//                    FileSize = fileEntity.FileSize,
//                    OriginalFileName = fileEntity.OriginalFileName,
//                    UploadDate = fileEntity.UploadDate,
//                    Metadata = metadata
//                };

//                return RequestResponse<FileAccessResult>.Success(result);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error accessing file {FileId}", fileId);
//                return RequestResponse<FileAccessResult>.InternalServerError("Failed to access file");
//            }
//        }

//        public async Task<RequestResponse<FileInfoDto>> GetFileInfoWithAccessAsync(
//            string fileId,
//            string? authToken = null,
//            CancellationToken cancellationToken = default)
//        {
//            try
//            {
//                var fileEntity = await _dbContext.Files
//                    .FirstOrDefaultAsync(f => f.FileId == fileId, cancellationToken);

//                if (fileEntity == null)
//                    return RequestResponse<FileInfoDto>.NotFound("File not found");

//                // التحقق الأساسي من الصلاحيات
//                var hasBasicAccess = await VerifyFileAccessAsync(fileId, authToken, basicInfoOnly: true);
//                if (!hasBasicAccess)
//                {
//                    return RequestResponse<FileInfoDto>.Unauthorized("Access to file info is restricted");
//                }

//                var result = new FileInfoDto
//                {
//                    FileId = fileId,
//                    OriginalFileName = fileEntity.OriginalFileName,
//                    StoredFileName = fileEntity.StoredFileName,
//                    RelativePath = fileEntity.FilePath,
//                    ContentType = fileEntity.ContentType,
//                    FileSizeInBytes = fileEntity.FileSize,
//                    CreatedAt = fileEntity.UploadDate,
//                    Metadata = new Dictionary<string, object>
//                    {
//                        ["AccessToken"] = await VerifyFileAccessAsync(fileId, authToken) ?
//                            GenerateAccessToken(fileId, TimeSpan.FromMinutes(30)) : null
//                    }
//                };

//                return RequestResponse<FileInfoDto>.Success(result);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting file info {FileId}", fileId);
//                return RequestResponse<FileInfoDto>.InternalServerError("Failed to get file info");
//            }
//        }


//        public async Task<bool> VerifyFileAccessAsync(string fileId, string? authToken, bool basicInfoOnly = false)
//        {
//            // 1. الملفات العامة لا تحتاج تصريح
//            var file = await _dbContext.Files
//                .Select(f => new { f.FileId, f.Metadata })
//                .FirstOrDefaultAsync(f => f.FileId == fileId);

//            if (file?.Metadata?.GetBool("IsPublic") == true)
//                return true;

//            // 2. التحقق من التوقيع إذا وجد
//            if (!string.IsNullOrEmpty(authToken) && ValidateAccessToken(authToken, fileId))
//                return true;

//            // 3. التحقق من قاعدة البيانات للصلاحيات
//            if (!string.IsNullOrEmpty(authToken))
//            {
//                var validPermission = await _dbContext.FileAccessPermissions
//                    .AnyAsync(p => p.FileId == fileId &&
//                                 p.AccessToken == authToken &&
//                                 (p.ExpiryDate == null || p.ExpiryDate > DateTime.UtcNow));

//                if (validPermission)
//                    return true;
//            }

//            // 4. للاستعلام عن المعلومات الأساسية فقط
//            if (basicInfoOnly)
//                return true;

//            return false;
//        }

//        public string GenerateAccessToken(string fileId, TimeSpan validity)
//        {
//            var expiry = DateTime.UtcNow.Add(validity).Ticks;
//            var data = $"{fileId}|{expiry}";

//            using var hmac = new HMACSHA256(_signingKey);
//            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
//            var signature = Convert.ToBase64String(hash);

//            return $"{expiry}.{signature}";
//        }

//        public bool ValidateAccessToken(string token, string fileId)
//        {
//            try
//            {
//                var parts = token.Split('.');
//                if (parts.Length != 2) return false;

//                var expiryTicks = long.Parse(parts[0]);
//                if (DateTime.UtcNow.Ticks > expiryTicks) return false;

//                var data = $"{fileId}|{expiryTicks}";
//                using var hmac = new HMACSHA256(_signingKey);
//                var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
//                var computedSignature = Convert.ToBase64String(computedHash);

//                return parts[1] == computedSignature;
//            }
//            catch
//            {
//                return false;
//            }
//        }

//        private async Task LogFileAccess(string fileId, string? authToken)
//        {
//            try
//            {
//                var accessRecord = new FileAccessLog
//                {
//                    FileId = fileId,
//                    AccessToken = authToken,
//                    AccessedAt = DateTime.UtcNow,
//                    IpAddress = "remote-ip" // يمكن الحصول عليه من IHttpContextAccessor
//                };

//                await _dbContext.FileAccessLogs.AddAsync(accessRecord);
//                await _dbContext.SaveChangesAsync();
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Failed to log file access for {FileId}", fileId);
//            }
//        }
//        public async Task<RequestResponse<FilePermissionResponse>> ChangeFilePermissionsAsync(
//        string fileId,
//        UpdateFilePermissionsRequest request,
//        string modifiedBy,
//        CancellationToken cancellationToken = default)
//        {
//            try
//            {
//                // 1. التحقق من صحة المدخلات
//                if (string.IsNullOrWhiteSpace(fileId))
//                    return RequestResponse<FilePermissionResponse>.BadRequest("File ID is required");

//                if (request == null)
//                    return RequestResponse<FilePermissionResponse>.BadRequest("Request data is required");

//                if (string.IsNullOrWhiteSpace(modifiedBy))
//                    return RequestResponse<FilePermissionResponse>.BadRequest("Modifier ID is required");

//                // 2. جلب الملف من قاعدة البيانات مع الصلاحيات
//                var fileEntity = await _dbContext.Files
//                    .Include(f => f.Permissions)
//                    .FirstOrDefaultAsync(f => f.FileId == fileId, cancellationToken);

//                if (fileEntity == null)
//                    return RequestResponse<FilePermissionResponse>.NotFound("File not found");

//                // 3. التحقق من صلاحيات المستخدم للتعديل
//                if (!fileEntity.HasPermission(modifiedBy, AccessLevel.FullControl))
//                    return RequestResponse<FilePermissionResponse>.Unauthorized("You don't have permission to modify this file's permissions");

//                // 4. تطبيق التغييرات على الصلاحيات
//                var newPermissions = new FilePermissions
//                {
//                    DefaultAccess = request.DefaultAccess,
//                    UserAccess = request.UserAccess ?? new Dictionary<string, AccessLevel>(),
//                    RoleAccess = request.RoleAccess ?? new Dictionary<string, AccessLevel>()
//                };

//                fileEntity.UpdatePermissions(newPermissions, modifiedBy);

//                // 5. معالجة صلاحيات الوصول المؤقتة إذا وجدت
//                if (request.TemporaryAccess != null)
//                {
//                    foreach (var tempAccess in request.TemporaryAccess)
//                    {
//                        var accessToken = GenerateAccessToken(fileId, tempAccess.Duration);

//                        var permission = new FileAccessPermission
//                        {
//                            FileId = fileId,
//                            AccessToken = accessToken,
//                            GrantedTo = tempAccess.UserId ?? tempAccess.RoleId,
//                            ExpiryDate = DateTime.UtcNow.Add(tempAccess.Duration),
//                            CreatedAt = DateTime.UtcNow
//                        };

//                        _dbContext.FileAccessPermissions.Add(permission);
//                    }
//                }

//                // 6. حفظ التغييرات في قاعدة البيانات
//                await _dbContext.SaveChangesAsync(cancellationToken);

//                // 7. إعداد الاستجابة
//                var response = new FilePermissionResponse
//                {
//                    FileId = fileId,
//                    DefaultAccess = fileEntity.Permissions.DefaultAccess,
//                    UserAccess = fileEntity.Permissions.UserAccess,
//                    RoleAccess = fileEntity.Permissions.RoleAccess,
//                    LastModified = fileEntity.LastModified,
//                    ModifiedBy = modifiedBy
//                };

//                return RequestResponse<FilePermissionResponse>.Success(response);
//            }
//            catch (DbUpdateConcurrencyException ex)
//            {
//                _logger.LogError(ex, "Concurrency conflict while updating permissions for file {FileId}", fileId);
//                return RequestResponse<FilePermissionResponse>.Conflict("File was modified by another user. Please refresh and try again.");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error changing permissions for file {FileId}", fileId);
//                return RequestResponse<FilePermissionResponse>.InternalServerError("Failed to update file permissions");
//            }
//        }
//    }
//}
using Common.Application.Contracts.interfaces;
using FileStorage.Application.Common.Extenions;
using FileStorage.Application.Contracts.DTOs;
using FileStorage.Application.Contracts.DTOs.File.Access;
using FileStorage.Application.Contracts.DTOs.Files;
using FileStorage.Application.Contracts.DTOs.Files.permission;
using FileStorage.Application.Contracts.Enum;
using FileStorage.Application.Contracts.Interfaces.Services.File;
using FileStorage.Application.Domain;
using FileStorage.Application.Domain.Access;
using FileStorage.Infrastructure.Persistence;
using FileStorage.Infrastructure.Persistence.Dispose;
using FileStorage.Infrastructure.Settings.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace FileStorage.Infrastructure.Service.FileStorage
{
    public class SecureFileAccessService : ISecureFileAccessService
    {
        private const int BufferSize = 81920;
        private readonly FileDbContext _dbContext;
        private readonly IAppLogger<SecureFileAccessService> _logger;
        private readonly FileStorageSettings _storageSettings;
        private readonly byte[] _signingKey;

        public SecureFileAccessService(
            FileDbContext dbContext,
            IAppLogger<SecureFileAccessService> logger,
            IOptions<FileStorageSettings> storageSettings)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _storageSettings = storageSettings?.Value ?? throw new ArgumentNullException(nameof(storageSettings));
            _signingKey = Encoding.UTF8.GetBytes(_storageSettings.SecretKey);
        }

        public async Task<RequestResponse<FileAccessResult>> GetFileWithAccessAsync(
            Guid fileId,
            string? authToken = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                // 1. التحقق من وجود الملف مع الصلاحيات
                var fileEntity = await _dbContext.Files
                    .Include(f => f.UserAccesses)
                    .Include(f => f.RoleAccesses)
                    .FirstOrDefaultAsync(f => f.FileId == fileId, cancellationToken);

                if (fileEntity == null)
                    return RequestResponse<FileAccessResult>.NotFound("File not found");

                // 2. التحقق من صلاحيات الوصول باستخدام النظام الجديد
                var hasAccess = await CheckFileAccessAsync(fileEntity, authToken);
                if (!hasAccess)
                {
                    _logger.LogWarning("Unauthorized access attempt for file {FileId}", fileId);
                    return RequestResponse<FileAccessResult>.Unauthorized("Access to this file is restricted");
                }

                // 3. الحصول على المسار الكامل للملف
                var fullPath = fileEntity.finalPath;

                if (!File.Exists(fullPath))
                    return RequestResponse<FileAccessResult>.NotFound("Physical file not found");

                // 4. إنشاء تيار الملف مع التحكم في الوصول
                var stream = new ControlledAccessFileStream(
                    fullPath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read,
                    BufferSize,
                    FileOptions.Asynchronous,
                    () => LogFileAccess(fileId, authToken));

                // 5. إعداد بيانات التعريف
                var metadata = new Dictionary<string, object>
                {
                    ["FileType"] = fileEntity.ContentType,
                    ["UploadDate"] = fileEntity.UploadDate.ToString("u"),
                    ["OriginalFileName"] = fileEntity.OriginalFileName,
                    ["AccessToken"] = GenerateAccessToken(fileId, TimeSpan.FromHours(1))
                };

                var result = new FileAccessResult
                {
                    FileId = fileId.ToString(),
                    FileStream = stream,
                    ContentType = fileEntity.ContentType,
                    FileSize = fileEntity.FileSize,
                    OriginalFileName = fileEntity.OriginalFileName,
                    UploadDate = fileEntity.UploadDate,
                    Metadata = metadata
                };

                return RequestResponse<FileAccessResult>.Success(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error accessing file {FileId}", fileId);
                return RequestResponse<FileAccessResult>.InternalServerError("Failed to access file");
            }
        }

        public async Task<RequestResponse<FileInfoDto>> GetFileInfoWithAccessAsync(
            Guid fileId,
            string? authToken = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var fileEntity = await _dbContext.Files
                    .Include(f => f.UserAccesses)
                    .Include(f => f.RoleAccesses)
                    .FirstOrDefaultAsync(f => f.FileId == fileId, cancellationToken);

                if (fileEntity == null)
                    return RequestResponse<FileInfoDto>.NotFound("File not found");

                // التحقق الأساسي من الصلاحيات باستخدام النظام الجديد
                var hasBasicAccess = await CheckBasicFileAccessAsync(fileEntity, authToken);
                if (!hasBasicAccess)
                {
                    return RequestResponse<FileInfoDto>.Unauthorized("Access to file info is restricted");
                }

                var result = new FileInfoDto
                {
                    FileId = fileId.ToString(),
                    OriginalFileName = fileEntity.OriginalFileName,
                    StoredFileName = fileEntity.SafeFileName,
                    RelativePath = fileEntity.finalPath,
                    ContentType = fileEntity.ContentType,
                    FileSizeInBytes = fileEntity.FileSize,
                    CreatedAt = fileEntity.UploadDate,
                    Metadata = new Dictionary<string, object>
                    {
                        ["AccessToken"] = await CheckFileAccessAsync(fileEntity, authToken) ?
                            GenerateAccessToken(fileId, TimeSpan.FromMinutes(30)) : null
                    }
                };

                return RequestResponse<FileInfoDto>.Success(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting file info {FileId}", fileId);
                return RequestResponse<FileInfoDto>.InternalServerError("Failed to get file info");
            }
        }

        private async Task<bool> CheckFileAccessAsync(StoredFile file, string? authToken)
        {
            // 1. الملفات العامة لا تحتاج تصريح
            if (file.DefaultAccess == AccessLevel.Read)
                return true;

            // 2. التحقق من التوقيع إذا وجد
            if (!string.IsNullOrEmpty(authToken))
            {
                if (ValidateAccessToken(authToken, file.FileId))
                    return true;

                // 3. التحقق من الصلاحيات المؤقتة
                var validPermission = await _dbContext.FileAccessPermissions
                    .AnyAsync(p => p.FileId == file.FileId &&
                                 p.AccessToken == authToken &&
                                 (p.ExpiryDate == null || p.ExpiryDate > DateTime.UtcNow));

                if (validPermission)
                    return true;
            }

            // 4. التحقق من الصلاحيات المباشرة للمستخدم/الدور
            // (يجب تنفيذ هذا الجزء حسب نظام المصادقة الخاص بك)
            // string currentUserId = ...;
            // string[] currentUserRoles = ...;

            // يمكنك تنفيذ هذا الجزء حسب احتياجاتك
            return false;
        }

        private async Task<bool> CheckBasicFileAccessAsync(StoredFile file, string? authToken)
        {
            // معلومات أساسية متاحة للجميع ما لم يكن الملف محظورًا تمامًا
            return file.DefaultAccess != AccessLevel.None;
        }

        public string GenerateAccessToken(Guid fileId, TimeSpan validity)
        {
            var expiry = DateTime.UtcNow.Add(validity).Ticks;
            var data = $"{fileId}|{expiry}";

            using var hmac = new HMACSHA256(_signingKey);
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
            var signature = Convert.ToBase64String(hash);

            return $"{expiry}.{signature}";
        }

        public bool ValidateAccessToken(string token, Guid fileId)
        {
            try
            {
                var parts = token.Split('.');
                if (parts.Length != 2) return false;

                var expiryTicks = long.Parse(parts[0]);
                if (DateTime.UtcNow.Ticks > expiryTicks) return false;

                var data = $"{fileId}|{expiryTicks}";
                using var hmac = new HMACSHA256(_signingKey);
                var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
                var computedSignature = Convert.ToBase64String(computedHash);

                return parts[1] == computedSignature;
            }
            catch
            {
                return false;
            }
        }

        private async Task LogFileAccess(Guid fileId, string? authToken)
        {
            try
            {
                var accessRecord = new FileAccessLog
                {
                    FileId = fileId,
                    AccessToken = authToken,
                    AccessedAt = DateTime.UtcNow,
                    IpAddress = "remote-ip" // يمكن الحصول عليه من IHttpContextAccessor
                };

                await _dbContext.FileAccessLogs.AddAsync(accessRecord);
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to log file access for {FileId}", fileId);
            }
        }

        public async Task<bool> VerifyFileAccessAsync(Guid fileId, string? authToken, bool basicInfoOnly = false)
        {
            // 1. جلب الملف مع صلاحياته
            var file = await _dbContext.Files
                .Include(f => f.UserAccesses)
                .Include(f => f.RoleAccesses)
                .FirstOrDefaultAsync(f => f.FileId == fileId);

            if (file == null)
                return false;

            // 2. استخدام الدوال المساعدة الموجودة
            return basicInfoOnly ?
                await CheckBasicFileAccessAsync(file, authToken) :
                await CheckFileAccessAsync(file, authToken);
        }
        public async Task<RequestResponse<FilePermissionResponse>> ChangeFilePermissionsAsync(
            Guid fileId,
            UpdateFilePermissionsRequest request,
            string modifiedBy,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (fileId==Guid.Empty)
                    return RequestResponse<FilePermissionResponse>.BadRequest("File ID is required");

                if (request == null)
                    return RequestResponse<FilePermissionResponse>.BadRequest("Request data is required");

                if (string.IsNullOrWhiteSpace(modifiedBy))
                    return RequestResponse<FilePermissionResponse>.BadRequest("Modifier ID is required");

                var fileEntity = await _dbContext.Files
                    .Include(f => f.UserAccesses)
                    .Include(f => f.RoleAccesses)
                    .FirstOrDefaultAsync(f => f.FileId == fileId, cancellationToken);

                if (fileEntity == null)
                    return RequestResponse<FilePermissionResponse>.NotFound("File not found");

                // 1. تحديث صلاحيات المستخدمين
                _dbContext.FileUserAccesses.RemoveRange(fileEntity.UserAccesses);
                if (request.UserAccess != null)
                {
                    foreach (var userAccess in request.UserAccess)
                    {
                        _dbContext.FileUserAccesses.Add(new FileUserAccess
                        {
                            FileId = fileId,
                            UserId = userAccess.Key,
                            AccessLevel = userAccess.Value
                        });
                    }
                }

                // 2. تحديث صلاحيات الأدوار
                _dbContext.FileRoleAccesses.RemoveRange(fileEntity.RoleAccesses);
                if (request.RoleAccess != null)
                {
                    foreach (var roleAccess in request.RoleAccess)
                    {
                        _dbContext.FileRoleAccesses.Add(new FileRoleAccess
                        {
                            FileId = fileId,
                            RoleName = roleAccess.Key,
                            AccessLevel = roleAccess.Value
                        });
                    }
                }

                // 3. تحديث الصلاحيات الافتراضية
                //fileEntity.DefaultAccess = request.DefaultAccess;
                //fileEntity.UpdateMetadata("PermissionsModifiedBy", modifiedBy, modifiedBy);

                // 4. معالجة الصلاحيات المؤقتة
                if (request.TemporaryAccess != null)
                {
                    foreach (var tempAccess in request.TemporaryAccess)
                    {
                        var accessToken = GenerateAccessToken(fileId, tempAccess.Duration);

                        _dbContext.FileAccessPermissions.Add(new FileAccessPermission
                        {
                            FileId = fileId,
                            AccessToken = accessToken,
                            GrantedTo = tempAccess.UserId ?? tempAccess.RoleId,
                            ExpiryDate = DateTime.UtcNow.Add(tempAccess.Duration),
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                }

                await _dbContext.SaveChangesAsync(cancellationToken);

                var response = new FilePermissionResponse
                {
                    FileId = fileId.ToString(),
                    DefaultAccess = fileEntity.DefaultAccess,
                    UserAccess = request.UserAccess ?? new Dictionary<string, AccessLevel>(),
                    RoleAccess = request.RoleAccess ?? new Dictionary<string, AccessLevel>(),
                    LastModified = fileEntity.LastModified,
                    ModifiedBy = modifiedBy
                };

                return RequestResponse<FilePermissionResponse>.Success(response);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogError(ex, "Concurrency conflict while updating permissions for file {FileId}", fileId);
                return RequestResponse<FilePermissionResponse>.Conflict("File was modified by another user. Please refresh and try again.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing permissions for file {FileId}", fileId);
                return RequestResponse<FilePermissionResponse>.InternalServerError("Failed to update file permissions");
            }
        }
    }
}
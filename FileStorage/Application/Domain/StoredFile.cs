////////using FileStorage.Application.Contracts.Enum;
////////using System;
////////using System.Collections.Generic;
////////using System.ComponentModel.DataAnnotations;
////////using System.ComponentModel.DataAnnotations.Schema;
////////using System.Linq;
////////using System.Text;
////////using System.Threading.Tasks;

////////namespace FileStorage.Application.Domain
////////{
////////    public class StoredFile
////////    {
////////        [Key]
////////        [MaxLength(32)]
////////        public string FileId { get; set; } = Guid.NewGuid().ToString("N");

////////        [MaxLength(32)]
////////        public string? OriginalFileId { get; set; }


////////        [Required]
////////        [MaxLength(255)]
////////        public string OriginalFileName { get; set; } = string.Empty;

////////        [Required]
////////        [MaxLength(255)]
////////        public string StoredFileName { get; set; } = string.Empty;

////////        [Required]
////////        [MaxLength(500)]
////////        public string FilePath { get; set; } = string.Empty;

////////        [Required]
////////        [MaxLength(100)]
////////        public string ContentType { get; set; } = string.Empty;

////////        [Required]
////////        public long FileSize { get; set; }

////////        [Required]
////////        public DateTime UploadDate { get; set; } = DateTime.UtcNow;

////////        public FileCategory Category { get; set; }

////////        [MaxLength(50)]
////////        public string? MediaType { get; set; }

////////        public bool IsPreviewable { get; set; }

////////        [Column(TypeName = "nvarchar(max)")]
////////        public Dictionary<string, object> Metadata { get; set; } = new();

////////        [NotMapped]
////////        public string StoragePath => System.IO.Path.Combine(FilePath, StoredFileName);
////////    }
////////}
//////using FileStorage.Application.Contracts.Enum;
//////using Microsoft.EntityFrameworkCore;
//////using System;
//////using System.Collections.Generic;
//////using System.ComponentModel.DataAnnotations;
//////using System.ComponentModel.DataAnnotations.Schema;

//////namespace FileStorage.Application.Domain
//////{
//////    [Table("StoredFiles")]
//////    [Index(nameof(FileId), IsUnique = true)]
//////    [Index(nameof(OriginalFileId))]
//////    [Index(nameof(FilePath))]
//////    [Index(nameof(UploadDate))]
//////    [Index(nameof(Category))]
//////    [Index(nameof(Status))]
//////    public class StoredFile
//////    {
//////        [Key]
//////        [MaxLength(32)]
//////        public string FileId { get; set; } = Guid.NewGuid().ToString("N");

//////        [MaxLength(32)]
//////        public string? OriginalFileId { get; set; }

//////        [Required]
//////        [MaxLength(255)]
//////        public string OriginalFileName { get; set; } = string.Empty;

//////        [Required]
//////        [MaxLength(255)]
//////        public string StoredFileName { get; set; } = string.Empty;

//////        [Required]
//////        [MaxLength(500)]
//////        public string FilePath { get; set; } = string.Empty;

//////        [Required]
//////        [MaxLength(100)]
//////        public string ContentType { get; set; } = string.Empty;

//////        [Required]
//////        public long FileSize { get; set; }

//////        [Required]
//////        public DateTime UploadDate { get; set; } = DateTime.UtcNow;

//////        public DateTime? LastModified { get; set; }

//////        public DateTime? DeletedAt { get; set; }

//////        [Required]
//////        public FileCategory Category { get; set; }

//////        [MaxLength(50)]
//////        public string? MediaType { get; set; }

//////        public bool IsPreviewable { get; set; }

//////        [MaxLength(20)]
//////        public string Status { get; set; } = "Active"; // Active, Deleted, Archived

//////        [ConcurrencyCheck]
//////        public byte[] Version { get; set; }

//////        [Column(TypeName = "json")]
//////        public Dictionary<string, object> Metadata { get; set; } = new();


//////        [NotMapped]
//////        public string StoragePath => Path.Combine(FilePath, StoredFileName);


//////        // Methods
//////        public void MarkAsDeleted()
//////        {
//////            Status = "Deleted";
//////            DeletedAt = DateTime.UtcNow;
//////            Metadata["DeletionInfo"] = new
//////            {
//////                Timestamp = DateTime.UtcNow,
//////                Operation = "DirectDelete"
//////            };
//////        }

//////        public void Restore()
//////        {
//////            if (Status == "Deleted")
//////            {
//////                Status = "Active";
//////                DeletedAt = null;
//////                Metadata.Remove("DeletionInfo");
//////            }
//////        }

//////        public void UpdateMetadata(string key, object value)
//////        {
//////            Metadata[key] = value;
//////            LastModified = DateTime.UtcNow;
//////        }

//////        public bool IsDeleted => Status == "Deleted";
//////    }
//////}
////using FileStorage.Application.Common;
////using FileStorage.Application.Contracts;
////using FileStorage.Application.Contracts.DTOs;
////using FileStorage.Application.Contracts.DTOs.Files.permission;
////using FileStorage.Application.Contracts.Enum;
////using FileStorage.Application.Domain.Access;
////using Microsoft.EntityFrameworkCore;
////using System.ComponentModel.DataAnnotations;
////using System.ComponentModel.DataAnnotations.Schema;
////using System.Text.Json;

////namespace FileStorage.Application.Domain
////{
////    [Index(nameof(FileId))]
////    [Index(nameof(FilePath))]
////    public class StoredFile
////    {
////        [Key]
////        [MaxLength(32)]
////        public string FileId { get; private set; } = Guid.NewGuid().ToString("N");

////        [MaxLength(32)]
////        public string? OriginalFileId { get; set; }

////        [Required]
////        [MaxLength(255)]
////        public string OriginalFileName { get; set; } = string.Empty;

////        [Required]
////        [MaxLength(255)]
////        public string StoredFileName { get; private set; } = string.Empty;

////        [Required]
////        [MaxLength(500)]
////        public string FilePath { get; private set; } = string.Empty;

////        [Required]
////        [MaxLength(100)]
////        public string ContentType { get; set; } = string.Empty;

////        [Required]
////        public long FileSize { get; set; }

////        [Required]
////        public DateTime UploadDate { get; private set; } = DateTime.UtcNow;

////        public DateTime? LastModified { get; private set; }
////        public DateTime? DeletedAt { get; private set; }

////        [Required]
////        public FileCategory Category { get; set; }

////        [MaxLength(50)]
////        public string? MediaType { get; set; }

////        public bool IsPreviewable { get; set; }

////        [Required]
////        public FileStatus Status { get; private set; } = FileStatus.Active;

////        [ConcurrencyCheck]
////        public byte[] Version { get; set; } = Array.Empty<byte>();

////        [Column(TypeName = "json")]
////        public Dictionary<string, object> Metadata { get; private set; } = new();

////        public AccessLevel DefaultAccess { get; set; } = AccessLevel.None;
////        public ICollection<FileAccessPermission> AccessPermissions { get; set; } = new List<FileAccessPermission>();


////        public ICollection<FileUserAccess> UserAccesses { get; set; } = new List<FileUserAccess>();
////        public ICollection<FileRoleAccess> RoleAccesses { get; set; } = new List<FileRoleAccess>();

////        [NotMapped]
////        public string StoragePath => Path.Combine(FilePath, StoredFileName);

////        // Methods
////        public StoredFile() { }

////        public StoredFile(
////        string originalFileName,
////        string storedFileName,
////        string filePath,
////        string contentType,
////        long fileSize,
////        FileCategory category,
////        FileTypeSystem fileTypeInfo,
////        Dictionary<string, object>? metadata = null)
////    {
////        OriginalFileName = originalFileName;
////        StoredFileName = storedFileName;
////        FilePath = filePath;
////        ContentType = contentType;
////        FileSize = fileSize;
////        UploadDate = DateTime.UtcNow;
////        Category = category;
////        MediaType = fileTypeInfo.MediaType.Name;
////        IsPreviewable = fileTypeInfo.Category.IsPreviewable();
////        Metadata = metadata ?? new();
////        Metadata["CreatedAt"] = UploadDate;
////    }
////        public void InitializePaths(string storedFileName, string filePath)
////        {
////            StoredFileName = storedFileName ?? throw new ArgumentNullException(nameof(storedFileName));
////            FilePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
////        }

////        public void UpdateMetadata(string key, object value, string modifiedBy)
////        {
////            if (string.IsNullOrWhiteSpace(key))
////                throw new ArgumentException("Key cannot be empty", nameof(key));

////            Metadata[key] = value;
////            LastModified = DateTime.UtcNow;
////            Metadata["LastModifiedBy"] = modifiedBy;
////        }

////        public void MarkAsDeleted(string deletedBy)
////        {
////            if (Status == FileStatus.Deleted) return;

////            Status = FileStatus.Deleted;
////            DeletedAt = DateTime.UtcNow;
////            Metadata["DeletionInfo"] = new
////            {
////                Timestamp = DateTime.UtcNow,
////                Operation = "DirectDelete",
////                DeletedBy = deletedBy
////            };
////        }

////        public void Restore()
////        {
////            if (Status != FileStatus.Deleted) return;

////            Status = FileStatus.Active;
////            DeletedAt = null;
////            Metadata.Remove("DeletionInfo");
////        }

////        public void UpdatePermissions(FilePermissions newPermissions, string modifiedBy)
////        {
////            Permissions = newPermissions ?? throw new ArgumentNullException(nameof(newPermissions));
////            LastModified = DateTime.UtcNow;
////            Metadata["PermissionsModifiedBy"] = modifiedBy;
////            Metadata["PermissionsModifiedAt"] = DateTime.UtcNow;
////        }

////        public bool HasPermission(string userId, AccessLevel requiredLevel)
////        {
////            return Permissions.CheckAccess(userId, requiredLevel);
////        }

////        [NotMapped]
////        public bool IsDeleted => Status == FileStatus.Deleted;
////        public void UpdateFileInfo(
////    string newOriginalFileName,
////    string newStoredFileName,
////    string newFilePath,
////    long newFileSize,
////    Dictionary<string, object> mergedMetadata,
////    string modifiedBy)
////        {
////            if (string.IsNullOrWhiteSpace(newOriginalFileName))
////                throw new ArgumentException("Original file name cannot be empty", nameof(newOriginalFileName));

////            if (string.IsNullOrWhiteSpace(newStoredFileName))
////                throw new ArgumentException("Stored file name cannot be empty", nameof(newStoredFileName));

////            if (string.IsNullOrWhiteSpace(newFilePath))
////                throw new ArgumentException("File path cannot be empty", nameof(newFilePath));

////            if (newFileSize <= 0)
////                throw new ArgumentOutOfRangeException(nameof(newFileSize), "File size must be greater than zero");

////            OriginalFileName = newOriginalFileName;
////            StoredFileName = newStoredFileName;
////            FilePath = newFilePath;
////            FileSize = newFileSize;

////            Metadata = mergedMetadata ?? new();
////            Metadata["LastModifiedBy"] = modifiedBy;
////            Metadata["LastModifiedAt"] = DateTime.UtcNow;

////            LastModified = DateTime.UtcNow;
////        }

////    }


////}


//using FileStorage.Application.Common;
//using FileStorage.Application.Contracts;
//using FileStorage.Application.Contracts.DTOs.Files.permission;
//using FileStorage.Application.Contracts.Enum;
//using FileStorage.Application.Domain.Access;
//using Microsoft.EntityFrameworkCore;
//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//namespace FileStorage.Application.Domain
//{
//    [Index(nameof(FileId))]
//    public class StoredFile
//    {
//        [Key]

//        public Guid FileId { get; private set; } 



//        [Required]
//        [MaxLength(255)]
//        public string OriginalFileName { get; set; } = string.Empty;


//        [Required]
//        [MaxLength(100)]
//        public string ContentType { get; set; } = string.Empty;

//        [Required]
//        public long FileSize { get; set; }

//        [Required]
//        public DateTime UploadDate { get; private set; } = DateTime.UtcNow;

//        public DateTime? LastModified { get; private set; }

//        public DateTime? DeletedAt { get; private set; }


//        [Required]
//        [MaxLength(300)]
//        public string SafeFileName { get; private set; }
//        [Required]
//        [MaxLength(10)]
//        public string Extension { get; private set; }

//        //[MaxLength(50)]
//        //public string? MediaType { get; set; }

//        public bool IsPreviewable { get; set; }

//        public FileStatus Status { get; private set; } = FileStatus.Active;

//        //[ConcurrencyCheck]
//        //public byte[] Version { get; set; } = Array.Empty<byte>();



//        public AccessLevel DefaultAccess { get; set; } = AccessLevel.None;

//        public ICollection<FileAccessPermission> AccessPermissions { get; set; } = new List<FileAccessPermission>();


//        public virtual ICollection<FileUserAccess> UserAccesses { get; set; } = new List<FileUserAccess>();
//        public virtual ICollection<FileRoleAccess> RoleAccesses { get; set; } = new List<FileRoleAccess>();
//        public virtual ICollection<VideoTranscodingJob> TranscodingJobs { get; set; } = new List<VideoTranscodingJob>();
//        public virtual ICollection<Thumbnail> Thumbnails { get; set; } = new List<Thumbnail>();

//        //[NotMapped]
//        //public string StoragePath => Path.Combine(FilePath, StoredFileName);

//        [NotMapped]
//        public bool IsDeleted => Status == FileStatus.Deleted;

//        // Constructors
//        public StoredFile() { }

//        public StoredFile(
//            string originalFileName,
//            string storedFileName,
//            string filePath,
//            string contentType,
//            long fileSize,
//            FileCategory category,
//            FileTypeSystem fileTypeInfo
//           )
//        {
//            OriginalFileName = originalFileName;
//            ContentType = contentType;
//            FileSize = fileSize;
//            UploadDate = DateTime.UtcNow;
//            IsPreviewable = fileTypeInfo.Category.IsPreviewable();
//            Status= FileStatus.Active;
//            DeletedAt = null;
//            DefaultAccess= AccessLevel.None;

//        }

//        // Methods
//        //public void InitializePaths(string storedFileName, string filePath)
//        //{
//        //    StoredFileName = storedFileName ?? throw new ArgumentNullException(nameof(storedFileName));
//        //    FilePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
//        //}

//        //public void UpdateMetadata(string key, object value, string modifiedBy)
//        //{
//        //    if (string.IsNullOrWhiteSpace(key))
//        //        throw new ArgumentException("Key cannot be empty", nameof(key));

//        //    Metadata[key] = value;
//        //    LastModified = DateTime.UtcNow;
//        //    Metadata["LastModifiedBy"] = modifiedBy;
//        //    Metadata["LastModifiedAt"] = DateTime.UtcNow;
//        //}

//        public void MarkAsDeleted(string deletedBy)
//        {
//            if (Status == FileStatus.Deleted) return;

//            Status = FileStatus.Deleted;
//            DeletedAt = DateTime.UtcNow;
//            //Metadata["DeletionInfo"] = new
//            //{
//            //    Timestamp = DateTime.UtcNow,
//            //    Operation = "DirectDelete",
//            //    DeletedBy = deletedBy
//            //};
//        }

//        public void Restore()
//        {
//            if (Status != FileStatus.Deleted) return;

//            Status = FileStatus.Active;
//            DeletedAt = null;
//            //Metadata.Remove("DeletionInfo");
//        }

//        //public void UpdatePermissions(FilePermissions newPermissions, string modifiedBy)
//        //{
//        //    if (newPermissions == null)
//        //        throw new ArgumentNullException(nameof(newPermissions));

//        //    LastModified = DateTime.UtcNow;
//        //    Metadata["PermissionsModifiedBy"] = modifiedBy;
//        //    Metadata["PermissionsModifiedAt"] = DateTime.UtcNow;
//        //}
//        public bool HasPermission(string userId, IEnumerable<string> userRoles, AccessLevel requiredLevel)
//        {
//            // 1. التحقق من الصلاحيات الخاصة بالمستخدم
//            if (UserAccesses.Any(u => u.UserId == userId && u.AccessLevel >= requiredLevel))
//                return true;

//            // 2. التحقق من الصلاحيات الخاصة بالأدوار
//            if (RoleAccesses.Any(r => userRoles.Contains(r.RoleName) && r.AccessLevel >= requiredLevel))
//                return true;

//            // 3. التحقق من الصلاحيات الافتراضية
//            return DefaultAccess >= requiredLevel;
//        }


//        public void UpdateFileInfo(
//            string newOriginalFileName,
//            string newStoredFileName,
//            string newFilePath,
//            long newFileSize,
//            string modifiedBy)
//        {
//            if (string.IsNullOrWhiteSpace(newOriginalFileName))
//                throw new ArgumentException("Original file name cannot be empty", nameof(newOriginalFileName));

//            if (string.IsNullOrWhiteSpace(newStoredFileName))
//                throw new ArgumentException("Stored file name cannot be empty", nameof(newStoredFileName));

//            if (string.IsNullOrWhiteSpace(newFilePath))
//                throw new ArgumentException("File path cannot be empty", nameof(newFilePath));

//            if (newFileSize <= 0)
//                throw new ArgumentOutOfRangeException(nameof(newFileSize), "File size must be greater than zero");

//            OriginalFileName = newOriginalFileName;
//            StoredFileName = newStoredFileName;
//            FilePath = newFilePath;
//            FileSize = newFileSize;

//            //Metadata = mergedMetadata ?? new();
//            //Metadata["LastModifiedBy"] = modifiedBy;
//            //Metadata["LastModifiedAt"] = DateTime.UtcNow;

//            LastModified = DateTime.UtcNow;
//        }
//    }
//}
using FileStorage.Application.Common.Class;
using FileStorage.Application.Contracts;
using FileStorage.Application.Contracts.Enum;
using FileStorage.Application.Contracts.Extensions;
using FileStorage.Application.Domain.Access;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FileStorage.Application.Domain
{
    [Table("StoredFiles")]
    [Index(nameof(FileId))]
    [Index(nameof(SafeFileName))]
    [Index(nameof(UploadDate))]
    [Index(nameof(Status))]
    [Index(nameof(ContentType))]
    public class StoredFile
    {
        [Key]
        public Guid FileId { get; private set; } = Guid.NewGuid();

        [Required]
        [MaxLength(255)]
        public string OriginalFileName { get; private set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string ContentType { get; private set; } = string.Empty;

        [Required]
        public long FileSize { get; private set; }

       public Guid FolderId { get; private set; }=Guid.Empty;

        [Required]
        public DateTime UploadDate { get; private set; } = DateTime.UtcNow;

        public DateTime? LastModified { get; private set; }
        public DateTime? DeletedAt { get; private set; }

        [Required]
        [MaxLength(300)]
        public string SafeFileName { get; private set; }

        [Required]
        [MaxLength(10)]
        public string Extension { get; private set; }

        public bool IsPreviewable { get; private set; }

        [Required]
        public FileStatus Status { get; private set; } = FileStatus.Active;

        [Required]
        public FileCategory Category { get; private set; }= FileCategory.unknown;

        [Required]
        public AccessLevel DefaultAccess { get; private set; } = AccessLevel.None;

        // Navigation properties
        public virtual ICollection<FileAccessPermission> AccessPermissions { get; private set; } = new List<FileAccessPermission>();
        public virtual ICollection<FileUserAccess> UserAccesses { get; private set; } = new List<FileUserAccess>();
        public virtual ICollection<FileRoleAccess> RoleAccesses { get; private set; } = new List<FileRoleAccess>();
        public virtual ICollection<VideoTranscodingJob> TranscodingJobs { get; private set; } = new List<VideoTranscodingJob>();
        public virtual ICollection<Thumbnail> Thumbnails { get; private set; } = new List<Thumbnail>();

        [NotMapped]
        public bool IsDeleted => Status == FileStatus.Deleted;
        [NotMapped]
        public string finalPath => FileHelpers.BuildFinalPath(@"G:\\programing\\learn\\3alamny\\wwwroot\\uploads", this.FolderId, this.Category, this.FileId.ToString(), this.SafeFileName);

        // Private constructor for EF Core
        private StoredFile() { }

        public StoredFile(
            Guid fileId,
            Guid folderId,
            string originalFileName,
            string contentType,
            long fileSize,
            string safeFileName,
            string extension,
            FileCategory category
           )
        {
            if (string.IsNullOrWhiteSpace(originalFileName))
                throw new ArgumentException("Original file name cannot be empty", nameof(originalFileName));

            if (string.IsNullOrWhiteSpace(contentType))
                throw new ArgumentException("Content type cannot be empty", nameof(contentType));

            if (fileSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(fileSize), "File size must be greater than zero");

            if (string.IsNullOrWhiteSpace(safeFileName))
                throw new ArgumentException("Safe file name cannot be empty", nameof(safeFileName));

            if (string.IsNullOrWhiteSpace(extension))
                throw new ArgumentException("Extension cannot be empty", nameof(extension));
            if (folderId == Guid.Empty)
                throw new ArgumentException("folderId cannot be empty", nameof(folderId));
            if (fileId == Guid.Empty)
                throw new ArgumentException("folderId cannot be empty", nameof(fileId));

            FileId = fileId;

            OriginalFileName = originalFileName;
            ContentType = contentType;
            FileSize = fileSize;
            SafeFileName = safeFileName;
            Extension = extension;
            Category = category;
            IsPreviewable = category.IsPreviewable();
            FolderId = folderId;
        }
        public StoredFile(
          Guid folderId,
          string originalFileName,
          string contentType,
          long fileSize,
          string safeFileName,
          string extension,
          FileCategory category
         )
        {
            if (string.IsNullOrWhiteSpace(originalFileName))
                throw new ArgumentException("Original file name cannot be empty", nameof(originalFileName));

            if (string.IsNullOrWhiteSpace(contentType))
                throw new ArgumentException("Content type cannot be empty", nameof(contentType));

            if (fileSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(fileSize), "File size must be greater than zero");

            if (string.IsNullOrWhiteSpace(safeFileName))
                throw new ArgumentException("Safe file name cannot be empty", nameof(safeFileName));

            if (string.IsNullOrWhiteSpace(extension))
                throw new ArgumentException("Extension cannot be empty", nameof(extension));
            if (folderId == Guid.Empty)
                throw new ArgumentException("folderId cannot be empty", nameof(folderId));
        


            OriginalFileName = originalFileName;
            ContentType = contentType;
            FileSize = fileSize;
            SafeFileName = safeFileName;
            Extension = extension;
            Category = category;
            IsPreviewable = category.IsPreviewable();
            FolderId = folderId;
        }
        public void FinalizeUploadDetails( string newContentType, string newExtension, FileCategory newCategory)
        {
            ContentType = newContentType;
            Extension = newExtension;
            Category = newCategory;
        }
        public void UpdateBasicInfo(
            string? newOriginalFileName,
            string? newContentType,
            string? modifiedBy,
             long newFileSize=default)
        {
           
            if(newOriginalFileName != null)
            OriginalFileName = newOriginalFileName;
            if(newContentType!=null)
            ContentType = newContentType;
            if(newFileSize != default)
            FileSize = newFileSize;
            LastModified = DateTime.UtcNow;
        }

        public void UpdateSafeName(string newSafeFileName, string newExtension, string modifiedBy)
        {
            if (string.IsNullOrWhiteSpace(newSafeFileName))
                throw new ArgumentException("Safe file name cannot be empty", nameof(newSafeFileName));

            if (string.IsNullOrWhiteSpace(newExtension))
                throw new ArgumentException("Extension cannot be empty", nameof(newExtension));

            SafeFileName = newSafeFileName;
            Extension = newExtension;
            LastModified = DateTime.UtcNow;
        }

        public void MarkAsDeleted(string deletedBy)
        {
            if (Status == FileStatus.Deleted) return;

            Status = FileStatus.Deleted;
            DeletedAt = DateTime.UtcNow;
        }

        public void SetMetadata(string contentType, string extension, FileCategory category)
        {
            ContentType = contentType;
            Extension = extension;
            Category = category;
        }
        public void Restore()
        {
            if (Status != FileStatus.Deleted) return;

            Status = FileStatus.Active;
            DeletedAt = null;
        }

        public void UpdateDefaultAccess(AccessLevel newAccessLevel, string modifiedBy)
        {
            DefaultAccess = newAccessLevel;
            LastModified = DateTime.UtcNow;
        }

        public bool HasPermission(string userId, IEnumerable<string> userRoles, AccessLevel requiredLevel)
        {
            // Check user-specific permissions
            if (UserAccesses.Any(u => u.UserId == userId && u.AccessLevel >= requiredLevel))
                return true;

            // Check role-based permissions
            if (RoleAccesses.Any(r => userRoles.Contains(r.RoleName) && r.AccessLevel >= requiredLevel))
                return true;

            // Check default access level
            return DefaultAccess >= requiredLevel;
        }

        public void MarkAsPreviewable(bool isPreviewable, string modifiedBy)
        {
            IsPreviewable = isPreviewable;
            LastModified = DateTime.UtcNow;
        }
    }
}
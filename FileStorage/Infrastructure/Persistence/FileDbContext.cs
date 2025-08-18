//////using FileStorage.Application.Domain;
//////using FileStorage.Application.Domain.Access;
//////using FileStorage.Application.Domain.FileStorage.Application.Domain;
//////using FileStorage.Infrastructure.Persistence.Configurations;
//////using Microsoft.EntityFrameworkCore;
//////using Microsoft.EntityFrameworkCore.ChangeTracking;
//////using Microsoft.EntityFrameworkCore.Metadata.Builders;
//////using System.Text.Json;
//////using System.Text.Json.Serialization;

//////namespace FileStorage.Infrastructure.Persistence
//////{
//////    public class FileDbContext : DbContext
//////    {
//////        private static readonly JsonSerializerOptions JsonOptions = new()
//////        {
//////            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
//////            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
//////            Converters = { new JsonStringEnumConverter() }
//////        };

//////        public DbSet<StoredFile> Files { get; set; }
//////        public DbSet<VideoTranscodingJob> TranscodingJobs { get; set; }
//////        public DbSet<VideoThumbnail> VideoThumbnails { get; set; }
//////        public DbSet<ChunkedUploadSession> ChunkedUploadSessions { get; set; }
//////        public DbSet<FileAccessPermission> FileAccessPermissions { get; set; }
//////        public DbSet<FileAccessLog> FileAccessLogs { get; set; }
//////        public DbSet<FileDeletionRecord> FileDeletionRecords { get; set; }
//////        public DbSet<ChunkedUploadChunk> ChunkedUploadChunks { get; set; }

//////        public FileDbContext(DbContextOptions<FileDbContext> options) : base(options)
//////        {
//////        }

//////        public static class ValueComparers
//////        {
//////            public static readonly ValueComparer<Dictionary<string, object>> DictionaryComparer =
//////                new(
//////                    (d1, d2) => JsonSerializer.Serialize(d1, JsonOptions) == JsonSerializer.Serialize(d2, JsonOptions),
//////                    d => JsonSerializer.Serialize(d, JsonOptions).GetHashCode(),
//////                    d => JsonSerializer.Deserialize<Dictionary<string, object>>(JsonSerializer.Serialize(d, JsonOptions), JsonOptions) ?? new()
//////                );
//////        }

//////        protected override void OnModelCreating(ModelBuilder modelBuilder)
//////        {
//////            base.OnModelCreating(modelBuilder);

//////            ConfigureStoredFileEntity(modelBuilder);
//////            ConfigureVideoTranscodingJobEntity(modelBuilder);
//////            ConfigureVideoThumbnailEntity(modelBuilder);
//////            ConfigureChunkedUploadSessionEntity(modelBuilder);
//////            ConfigureFileAccessPermissionEntity(modelBuilder);
//////            ConfigureFileAccessLogEntity(modelBuilder);
//////            ConfigureFileDeletionRecordEntity(modelBuilder);
//////        }

//////        private static void ConfigureStoredFileEntity(ModelBuilder modelBuilder)
//////        {
//////            modelBuilder.Entity<StoredFile>(entity =>
//////            {
//////                entity.HasKey(f => f.FileId);

//////                entity.Property(f => f.FileId)
//////                    .HasMaxLength(32)
//////                    .IsRequired();

//////                entity.Property(f => f.OriginalFileName)
//////                    .HasMaxLength(255)
//////                    .IsRequired();

//////                entity.Property(f => f.FilePath)
//////                    .HasMaxLength(500)
//////                    .IsRequired();

//////                entity.Property(f => f.ContentType)
//////                    .HasMaxLength(100)
//////                    .IsRequired();

//////                entity.Property(f => f.Category)
//////                    .IsRequired();

//////                entity.Property(f => f.UploadDate)
//////                    .IsRequired();



//////                entity.Property(e => e.Metadata)
//////                    .HasConversion(
//////                        v => JsonSerializer.Serialize(v, JsonOptions),
//////                        v => JsonSerializer.Deserialize<Dictionary<string, object>>(v, JsonOptions) ?? new())
//////                    .Metadata.SetValueComparer(ValueComparers.DictionaryComparer);
//////            });
//////        }

//////        private static void ConfigureVideoTranscodingJobEntity(ModelBuilder modelBuilder)
//////        {
//////            modelBuilder.Entity<VideoTranscodingJob>(entity =>
//////            {
//////                entity.HasKey(j => j.JobId);

//////                entity.Property(j => j.JobId)
//////                    .HasMaxLength(32)
//////                    .IsRequired();

//////                entity.Property(j => j.FileId)
//////                    .HasMaxLength(32)
//////                    .IsRequired();

//////                entity.Property(j => j.Status)
//////                    .IsRequired()
//////                    .HasConversion<string>();

//////                entity.Property(j => j.CreatedAt)
//////                    .IsRequired();

//////                entity.Property(j => j.CompletedAt)
//////                    .IsRequired(false);

//////                entity.HasOne(j => j.File)
//////                    .WithMany()
//////                    .HasForeignKey(j => j.FileId)
//////                    .IsRequired()
//////                    .OnDelete(DeleteBehavior.Cascade);
//////            });
//////        }

//////        private static void ConfigureVideoThumbnailEntity(ModelBuilder modelBuilder)
//////        {
//////            modelBuilder.Entity<VideoThumbnail>(entity =>
//////            {
//////                entity.HasKey(t => t.ThumbnailId);

//////                entity.Property(t => t.ThumbnailId)
//////                    .HasMaxLength(32)
//////                    .IsRequired();

//////                entity.Property(t => t.FileId)
//////                    .HasMaxLength(32)
//////                    .IsRequired();

//////                entity.Property(t => t.ThumbnailPath)
//////                    .HasMaxLength(500)
//////                    .IsRequired();

//////                entity.Property(t => t.Width)
//////                    .IsRequired();

//////                entity.Property(t => t.Height)
//////                    .IsRequired();

//////                entity.Property(t => t.CaptureTime)
//////                    .IsRequired();

//////                entity.HasOne(t => t.File)
//////                    .WithMany()
//////                    .HasForeignKey(t => t.FileId)
//////                    .IsRequired()
//////                    .OnDelete(DeleteBehavior.Cascade);
//////            });
//////        }

//////        private static void ConfigureChunkedUploadSessionEntity(ModelBuilder modelBuilder)
//////        {
//////            modelBuilder.Entity<ChunkedUploadSession>(entity =>
//////            {
//////                entity.HasKey(e => e.SessionId);

//////                entity.Property(e => e.SessionId)
//////                    .HasMaxLength(32)
//////                    .IsRequired();

//////                entity.Property(e => e.FileId)
//////                    .HasMaxLength(32)
//////                    .IsRequired(false);

//////                entity.Property(e => e.OriginalFileName)
//////                    .HasMaxLength(255)
//////                    .IsRequired();

//////                entity.Property(e => e.SafeFileName)
//////                    .HasMaxLength(255)
//////                    .IsRequired();

//////                entity.Property(e => e.ContentType)
//////                    .HasMaxLength(100)
//////                    .IsRequired();

//////                entity.Property(e => e.RelativePath)
//////                    .HasMaxLength(500)
//////                    .IsRequired();

//////                entity.Property(e => e.Status)
//////                    .HasConversion<string>()
//////                    .IsRequired();

//////                entity.Property(e => e.StartedAt)
//////                    .IsRequired();

//////                entity.Property(e => e.ExpiresAt)
//////                    .IsRequired();

//////                entity.HasOne(e => e.File)
//////                    .WithMany()
//////                    .HasForeignKey(e => e.FileId)
//////                    .IsRequired(false)
//////                    .OnDelete(DeleteBehavior.SetNull);
//////                entity.HasMany(e => e.Chunks)
//////             .WithOne(c => c.Session)
//////             .HasForeignKey(c => c.SessionId)
//////             .OnDelete(DeleteBehavior.Cascade);

//////                entity.Property(e => e.Metadata)
//////                    .HasConversion(
//////                        v => JsonSerializer.Serialize(v, JsonOptions),
//////                        v => JsonSerializer.Deserialize<Dictionary<string, object>>(v, JsonOptions) ?? new())
//////                    .Metadata.SetValueComparer(ValueComparers.DictionaryComparer);
//////            });
//////        }

//////        private static void ConfigureFileAccessPermissionEntity(ModelBuilder modelBuilder)
//////        {
//////            modelBuilder.Entity<FileAccessPermission>(entity =>
//////            {
//////                entity.HasKey(p => p.Id);

//////                entity.Property(p => p.FileId)
//////                    .HasMaxLength(32)
//////                    .IsRequired();

//////                entity.Property(p => p.AccessToken)
//////                    .IsRequired();

//////                entity.Property(p => p.CreatedAt)
//////                    .IsRequired();

//////                entity.Property(p => p.GrantedTo)
//////                    .IsRequired();

//////                entity.HasOne(p => p.File)
//////                    .WithMany()
//////                    .HasForeignKey(p => p.FileId)
//////                    .IsRequired()
//////                    .OnDelete(DeleteBehavior.Cascade);
//////            });
//////        }

//////        private static void ConfigureFileAccessLogEntity(ModelBuilder modelBuilder)
//////        {
//////            modelBuilder.Entity<FileAccessLog>(entity =>
//////            {
//////                entity.HasKey(l => l.Id);

//////                entity.Property(l => l.FileId)
//////                    .HasMaxLength(32)
//////                    .IsRequired();

//////                entity.Property(l => l.AccessToken)
//////                    .HasMaxLength(100)
//////                    .IsRequired();

//////                entity.Property(l => l.AccessedAt)
//////                    .IsRequired();

//////                entity.Property(l => l.IpAddress)
//////                    .HasMaxLength(50)
//////                    .IsRequired();

//////                entity.HasOne(l => l.File)
//////                    .WithMany()
//////                    .HasForeignKey(l => l.FileId)
//////                    .IsRequired()
//////                    .OnDelete(DeleteBehavior.Cascade);
//////            });
//////        }

//////        private static void ConfigureFileDeletionRecordEntity(ModelBuilder modelBuilder)
//////        {
//////            modelBuilder.Entity<FileDeletionRecord>(entity =>
//////            {
//////                entity.HasKey(d => d.Id);

//////                entity.Property(d => d.Id)
//////                    .HasMaxLength(32)
//////                    .IsRequired();

//////                entity.Property(d => d.FileId)
//////                    .HasMaxLength(32)
//////                    .IsRequired();

//////                entity.Property(d => d.FileName)
//////                    .HasMaxLength(255)
//////                    .IsRequired();

//////                entity.Property(d => d.DeletedAt)
//////                    .IsRequired();

//////                entity.HasOne(d => d.File)
//////                    .WithMany()
//////                    .HasForeignKey(d => d.FileId)
//////                    .IsRequired()
//////                    .OnDelete(DeleteBehavior.Cascade);
//////            });
//////        }
//////    }
//////}
////using FileStorage.Application.Domain;
////using FileStorage.Application.Domain.Access;
////using FileStorage.Application.Domain.FileStorage.Application.Domain;
////using FileStorage.Infrastructure.Persistence.Configurations;
////using Microsoft.EntityFrameworkCore;
////using Microsoft.EntityFrameworkCore.ChangeTracking;
////using Microsoft.EntityFrameworkCore.Metadata.Builders;
////using System.Text.Json;
////using System.Text.Json.Serialization;

////namespace FileStorage.Infrastructure.Persistence
////{
////    public class FileDbContext : DbContext
////    {
////        private static readonly JsonSerializerOptions JsonOptions = new()
////        {
////            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
////            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
////            Converters = { new JsonStringEnumConverter() }
////        };

////        public DbSet<StoredFile> Files { get; set; }
////        public DbSet<VideoTranscodingJob> TranscodingJobs { get; set; }
////        public DbSet<VideoThumbnail> VideoThumbnails { get; set; }
////        public DbSet<ChunkedUploadSession> ChunkedUploadSessions { get; set; }
////        public DbSet<FileAccessPermission> FileAccessPermissions { get; set; }
////        public DbSet<FileAccessLog> FileAccessLogs { get; set; }
////        public DbSet<FileDeletionRecord> FileDeletionRecords { get; set; }
////        public DbSet<ChunkedUploadChunk> ChunkedUploadChunks { get; set; }
////        public DbSet<FileUserAccess> FileUserAccesses { get; set; }
////        public DbSet<FileRoleAccess> FileRoleAccesses { get; set; }

////        public FileDbContext(DbContextOptions<FileDbContext> options) : base(options)
////        {
////        }

////        public static class ValueComparers
////        {
////            public static readonly ValueComparer<Dictionary<string, object>> DictionaryComparer =
////                new(
////                    (d1, d2) => d1 == d2 || (d1 != null && d2 != null && JsonSerializer.Serialize(d1, JsonOptions) == JsonSerializer.Serialize(d2, JsonOptions)),
////                    d => d == null ? 0 : JsonSerializer.Serialize(d, JsonOptions).GetHashCode(),
////                    d => d == null ? new Dictionary<string, object>() :
////                        JsonSerializer.Deserialize<Dictionary<string, object>>(JsonSerializer.Serialize(d, JsonOptions), JsonOptions) ?? new()
////                );

////            public static readonly ValueComparer<string[]> StringArrayComparer =
////                new(
////                    (a1, a2) => a1 == a2 || (a1 != null && a2 != null && a1.SequenceEqual(a2)),
////                    a => a == null ? 0 : a.Aggregate(0, (hash, item) => HashCode.Combine(hash, item.GetHashCode())),
////                    a => a == null ? Array.Empty<string>() : a.ToArray()
////                );
////            public static readonly ValueComparer<int[]> IntArrayComparer =
////     new(
////         (a1, a2) => a1 == a2 || (a1 != null && a2 != null && a1.SequenceEqual(a2)),
////         a => a == null ? 0 : a.Aggregate(0, (hash, item) => HashCode.Combine(hash, item)),
////         a => a == null ? Array.Empty<int>() : a.ToArray()
////     );

////        }

////        protected override void OnModelCreating(ModelBuilder modelBuilder)
////        {
////            base.OnModelCreating(modelBuilder);

////            ConfigureStoredFileEntity(modelBuilder);
////            ConfigureVideoTranscodingJobEntity(modelBuilder);
////            ConfigureVideoThumbnailEntity(modelBuilder);
////            ConfigureChunkedUploadSessionEntity(modelBuilder);
////            ConfigureFileAccessPermissionEntity(modelBuilder);
////            ConfigureFileAccessLogEntity(modelBuilder);
////            ConfigureFileDeletionRecordEntity(modelBuilder);
////            ConfigureFileUserAccessEntity(modelBuilder);
////            ConfigureFileRoleAccessEntity(modelBuilder);
////        }

////        private static void ConfigureStoredFileEntity(ModelBuilder modelBuilder)
////        {
////            modelBuilder.Entity<StoredFile>(entity =>
////            {
////                entity.HasKey(f => f.FileId);

////                entity.Property(f => f.FileId)
////                    .HasMaxLength(32)
////                    .IsRequired();

////                entity.Property(f => f.OriginalFileName)
////                    .HasMaxLength(255)
////                    .IsRequired();

////                entity.Property(f => f.StoredFileName)
////                    .HasMaxLength(255)
////                    .IsRequired();

////                entity.Property(f => f.FilePath)
////                    .HasMaxLength(500)
////                    .IsRequired();

////                entity.Property(f => f.ContentType)
////                    .HasMaxLength(100)
////                    .IsRequired();

////                entity.Property(f => f.Category)
////                    .IsRequired();

////                entity.Property(f => f.Status)
////                    .IsRequired()
////                    .HasConversion<string>();

////                entity.Property(f => f.UploadDate)
////                    .IsRequired();



////                entity.HasMany(f => f.UserAccesses)
////                    .WithOne(a => a.File)
////                    .HasForeignKey(a => a.FileId)
////                    .OnDelete(DeleteBehavior.Cascade);

////                entity.HasMany(f => f.RoleAccesses)
////                    .WithOne(a => a.File)
////                    .HasForeignKey(a => a.FileId)
////                    .OnDelete(DeleteBehavior.Cascade);

////                entity.HasMany(f => f.TranscodingJobs)
////                    .WithOne(j => j.File)
////                    .HasForeignKey(j => j.FileId)
////                    .OnDelete(DeleteBehavior.Cascade);

////                entity.HasMany(f => f.Thumbnails)
////                    .WithOne(t => t.File)
////                    .HasForeignKey(t => t.FileId)
////                    .OnDelete(DeleteBehavior.Cascade);
////            });
////        }

////        private static void ConfigureVideoTranscodingJobEntity(ModelBuilder modelBuilder)
////        {
////            modelBuilder.Entity<VideoTranscodingJob>(entity =>
////            {
////                entity.HasKey(j => j.JobId);

////                entity.Property(j => j.JobId)
////                    .HasMaxLength(32)
////                    .IsRequired();

////                entity.Property(j => j.FileId)
////                    .HasMaxLength(32)
////                    .IsRequired();

////                entity.Property(j => j.Status)
////                    .IsRequired()
////                    .HasConversion<string>();

////                entity.Property(j => j.CreatedAt)
////                    .IsRequired();



////                entity.HasOne(j => j.File)
////                    .WithMany(f => f.TranscodingJobs)
////                    .HasForeignKey(j => j.FileId)
////                    .OnDelete(DeleteBehavior.Cascade);
////            });
////        }

////        private static void ConfigureVideoThumbnailEntity(ModelBuilder modelBuilder)
////        {
////            modelBuilder.Entity<VideoThumbnail>(entity =>
////            {
////                entity.HasKey(t => t.ThumbnailId);

////                entity.Property(t => t.ThumbnailId)
////                    .HasMaxLength(32)
////                    .IsRequired();

////                entity.Property(t => t.FileId)
////                    .HasMaxLength(32)
////                    .IsRequired();

////                entity.Property(t => t.ThumbnailPath)
////                    .HasMaxLength(500)
////                    .IsRequired();

////                entity.HasOne(t => t.File)
////                    .WithMany(f => f.Thumbnails)
////                    .HasForeignKey(t => t.FileId)
////                    .OnDelete(DeleteBehavior.Cascade);
////            });
////        }

////        private static void ConfigureChunkedUploadSessionEntity(ModelBuilder modelBuilder)
////        {
////            modelBuilder.Entity<ChunkedUploadSession>(entity =>
////            {
////                entity.HasKey(e => e.SessionId);

////                entity.Property(e => e.SessionId)
////                    .HasMaxLength(32)
////                    .IsRequired();

////                entity.Property(e => e.FileId)
////                    .HasMaxLength(32)
////                    .IsRequired(false);

////                //entity.Property(e => e.MissingChunks)
////                //    .HasConversion(
////                //        v => JsonSerializer.Serialize(v, JsonOptions),
////                //        v => JsonSerializer.Deserialize<int[]>(v, JsonOptions) ?? Array.Empty<int>())
////                //    .Metadata.SetValueComparer(ValueComparers.StringArrayComparer);
////                entity.Property(e => e.MissingChunks)
////           .HasConversion(
////               v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
////               v => JsonSerializer.Deserialize<int[]>(v, (JsonSerializerOptions)null) ?? Array.Empty<int>())
////           .Metadata.SetValueComparer(
////               new ValueComparer<int[]>(
////                   (c1, c2) => c1.SequenceEqual(c2),
////                   c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
////                   c => c.ToArray()));

////                entity.HasOne(e => e.File)
////                    .WithMany()
////                    .HasForeignKey(e => e.FileId)
////                    .OnDelete(DeleteBehavior.SetNull);

////                entity.HasMany(e => e.Chunks)
////                    .WithOne(c => c.Session)
////                    .HasForeignKey(c => c.SessionId)
////                    .OnDelete(DeleteBehavior.Cascade);
////            });
////        }

////        private static void ConfigureFileAccessPermissionEntity(ModelBuilder modelBuilder)
////        {
////            modelBuilder.Entity<FileAccessPermission>(entity =>
////            {
////                entity.HasKey(p => p.Id);

////                entity.Property(p => p.FileId)
////                    .HasMaxLength(32)
////                    .IsRequired();

////                entity.HasOne(p => p.File)
////                    .WithMany()
////                    .HasForeignKey(p => p.FileId)
////                    .OnDelete(DeleteBehavior.Cascade);
////            });
////        }

////        private static void ConfigureFileAccessLogEntity(ModelBuilder modelBuilder)
////        {
////            modelBuilder.Entity<FileAccessLog>(entity =>
////            {
////                entity.HasKey(l => l.Id);

////                entity.Property(l => l.FileId)
////                    .HasMaxLength(32)
////                    .IsRequired();

////                entity.HasOne(l => l.File)
////                    .WithMany()
////                    .HasForeignKey(l => l.FileId)
////                    .OnDelete(DeleteBehavior.Cascade);
////            });
////        }

////        private static void ConfigureFileDeletionRecordEntity(ModelBuilder modelBuilder)
////        {
////            modelBuilder.Entity<FileDeletionRecord>(entity =>
////            {
////                entity.HasKey(d => d.Id);

////                entity.Property(d => d.Id)
////                    .HasMaxLength(32)
////                    .IsRequired();

////                entity.Property(d => d.FileId)
////                    .HasMaxLength(32)
////                    .IsRequired();

////                entity.HasOne(d => d.File)
////                    .WithMany()
////                    .HasForeignKey(d => d.FileId)
////                    .OnDelete(DeleteBehavior.Cascade);
////            });
////        }

////        private static void ConfigureFileUserAccessEntity(ModelBuilder modelBuilder)
////        {
////            modelBuilder.Entity<FileUserAccess>(entity =>
////            {
////                entity.HasKey(a => a.Id);

////                entity.Property(a => a.Id)
////                    .HasMaxLength(32)
////                    .IsRequired();

////                entity.Property(a => a.FileId)
////                    .HasMaxLength(32)
////                    .IsRequired();

////                entity.Property(a => a.UserId)
////                    .HasMaxLength(450)
////                    .IsRequired();

////                entity.Property(a => a.AccessLevel)
////                    .IsRequired()
////                    .HasConversion<string>();

////                entity.HasOne(a => a.File)
////                    .WithMany(f => f.UserAccesses)
////                    .HasForeignKey(a => a.FileId)
////                    .OnDelete(DeleteBehavior.Cascade);
////            });
////        }

////        private static void ConfigureFileRoleAccessEntity(ModelBuilder modelBuilder)
////        {
////            modelBuilder.Entity<FileRoleAccess>(entity =>
////            {
////                entity.HasKey(a => a.Id);

////                entity.Property(a => a.Id)
////                    .HasMaxLength(32)
////                    .IsRequired();

////                entity.Property(a => a.FileId)
////                    .HasMaxLength(32)
////                    .IsRequired();

////                entity.Property(a => a.RoleName)
////                    .HasMaxLength(256)
////                    .IsRequired();

////                entity.Property(a => a.AccessLevel)
////                    .IsRequired()
////                    .HasConversion<string>();

////                entity.HasOne(a => a.File)
////                    .WithMany(f => f.RoleAccesses)
////                    .HasForeignKey(a => a.FileId)
////                    .OnDelete(DeleteBehavior.Cascade);
////            });
////        }
////    }
////}
//using FileStorage.Application.Domain;
//using FileStorage.Application.Domain.Access;
//using FileStorage.Application.Domain.Chunked;
//using FileStorage.Application.Domain.FileStorage.Application.Domain;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.ChangeTracking;
//using System.Text.Json;

//namespace FileStorage.Infrastructure.Persistence
//{
//    public class FileDbContext : DbContext
//    {
//        public DbSet<StoredFile> Files { get; set; }
//        public DbSet<VideoTranscodingJob> TranscodingJobs { get; set; }
//        public DbSet<Thumbnail> VideoThumbnails { get; set; }
//        public DbSet<MasterUploadSession> MasterUploadSessions { get; set; }
//        public DbSet<ChunkedUploadSession> ChunkedUploadSessions { get; set; }
//        public DbSet<FileAccessPermission> FileAccessPermissions { get; set; }
//        public DbSet<FileAccessLog> FileAccessLogs { get; set; }
//        public DbSet<FileDeletionRecord> FileDeletionRecords { get; set; }
//        public DbSet<ChunkedUploadChunk> ChunkedUploadChunks { get; set; }
//        public DbSet<FileUserAccess> FileUserAccesses { get; set; }
//        public DbSet<FileRoleAccess> FileRoleAccesses { get; set; }

//        public FileDbContext(DbContextOptions<FileDbContext> options) : base(options)
//        {
//        }

//        public static class ValueComparers
//        {
//            public static readonly ValueComparer<int[]> IntArrayComparer =
//                new(
//                    (a1, a2) => a1 == a2 || (a1 != null && a2 != null && a1.SequenceEqual(a2)),
//                    a => a == null ? 0 : a.Aggregate(0, (hash, item) => HashCode.Combine(hash, item)),
//                    a => a == null ? Array.Empty<int>() : a.ToArray()
//                );
//        }

//        protected override void OnModelCreating(ModelBuilder modelBuilder)
//        {
//            base.OnModelCreating(modelBuilder);

//            ConfigureStoredFileEntity(modelBuilder);
//            ConfigureVideoTranscodingJobEntity(modelBuilder);
//            ConfigureVideoThumbnailEntity(modelBuilder);
//            ConfigureChunkedUploadSessionEntity(modelBuilder);
//            ConfigureFileAccessPermissionEntity(modelBuilder);
//            ConfigureFileAccessLogEntity(modelBuilder);
//            ConfigureFileDeletionRecordEntity(modelBuilder);
//            ConfigureFileUserAccessEntity(modelBuilder);
//            ConfigureFileRoleAccessEntity(modelBuilder);
//        }

//        private static void ConfigureStoredFileEntity(ModelBuilder modelBuilder)
//        {
//            modelBuilder.Entity<StoredFile>(entity =>
//            {
//                entity.HasKey(f => f.FileId);

//                entity.Property(f => f.FileId)
//                    .HasMaxLength(32)
//                    .IsRequired();

//                entity.Property(f => f.OriginalFileName)
//                    .HasMaxLength(255)
//                    .IsRequired();



//                entity.Property(f => f.ContentType)
//                    .HasMaxLength(100)
//                    .IsRequired();

//                entity.Property(f => f.Category)
//                    .IsRequired();

//                entity.Property(f => f.Status)
//                    .IsRequired()
//                    .HasConversion<string>();

//                entity.Property(f => f.UploadDate)
//                    .IsRequired();

//                entity.HasMany(f => f.UserAccesses)
//                    .WithOne(a => a.File)
//                    .HasForeignKey(a => a.FileId)
//                    .OnDelete(DeleteBehavior.Cascade);

//                entity.HasMany(f => f.RoleAccesses)
//                    .WithOne(a => a.File)
//                    .HasForeignKey(a => a.FileId)
//                    .OnDelete(DeleteBehavior.Cascade);

//                entity.HasMany(f => f.TranscodingJobs)
//                    .WithOne(j => j.File)
//                    .HasForeignKey(j => j.FileId)
//                    .OnDelete(DeleteBehavior.Cascade);

//                entity.HasMany(f => f.Thumbnails)
//                    .WithOne(t => t.File)
//                    .HasForeignKey(t => t.FileId)
//                    .OnDelete(DeleteBehavior.Cascade);
//            });
//        }

//        private static void ConfigureVideoTranscodingJobEntity(ModelBuilder modelBuilder)
//        {
//            modelBuilder.Entity<VideoTranscodingJob>(entity =>
//            {
//                entity.HasKey(j => j.JobId);

//                entity.Property(j => j.JobId)
//                    .HasMaxLength(32)
//                    .IsRequired();

//                entity.Property(j => j.FileId)
//                    .HasMaxLength(32)
//                    .IsRequired();

//                entity.Property(j => j.Status)
//                    .IsRequired()
//                    .HasConversion<string>();

//                entity.Property(j => j.CreatedAt)
//                    .IsRequired();

//                entity.HasOne(j => j.File)
//                    .WithMany(f => f.TranscodingJobs)
//                    .HasForeignKey(j => j.FileId)
//                    .OnDelete(DeleteBehavior.Cascade);
//            });
//        }

//        private static void ConfigureVideoThumbnailEntity(ModelBuilder modelBuilder)
//        {
//            modelBuilder.Entity<Thumbnail>(entity =>
//            {
//                entity.HasKey(t => t.ThumbnailId);

//                entity.Property(t => t.ThumbnailId)
//                    .HasMaxLength(32)
//                    .IsRequired();

//                entity.Property(t => t.FileId)
//                    .HasMaxLength(32)
//                    .IsRequired();

//                entity.Property(t => t.ThumbnailPath)
//                    .HasMaxLength(500)
//                    .IsRequired();

//                entity.HasOne(t => t.File)
//                    .WithMany(f => f.Thumbnails)
//                    .HasForeignKey(t => t.FileId)
//                    .OnDelete(DeleteBehavior.Cascade);
//            });
//        }

//        private static void ConfigureChunkedUploadSessionEntity(ModelBuilder modelBuilder)
//        {
//            modelBuilder.Entity<ChunkedUploadSession>(entity =>
//            {
//                entity.HasKey(e => e.SessionId);

//                entity.Property(e => e.SessionId)
//                    .HasMaxLength(32)
//                    .IsRequired();

//                entity.Property(e => e.FileId)
//                    .IsRequired(false);

//                entity.Property(e => e.MissingChunks)
//                    .HasConversion(
//                        v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
//                        v => JsonSerializer.Deserialize<int[]>(v, (JsonSerializerOptions)null) ?? Array.Empty<int>())
//                    .Metadata.SetValueComparer(ValueComparers.IntArrayComparer);

//                entity.HasOne(e => e.File)
//                    .WithMany()
//                    .HasForeignKey(e => e.FileId)
//                    .OnDelete(DeleteBehavior.SetNull);

//                entity.HasMany(e => e.Chunks)
//                    .WithOne(c => c.Session)
//                    .HasForeignKey(c => c.SessionId)
//                    .OnDelete(DeleteBehavior.Cascade);
//            });
//        }

//        private static void ConfigureFileAccessPermissionEntity(ModelBuilder modelBuilder)
//        {
//            modelBuilder.Entity<FileAccessPermission>(entity =>
//            {
//                entity.HasKey(p => p.Id);

//                entity.Property(p => p.FileId)
//                    .HasMaxLength(32)
//                    .IsRequired();

//                entity.HasOne(p => p.File)
//                    .WithMany()
//                    .HasForeignKey(p => p.FileId)
//                    .OnDelete(DeleteBehavior.Cascade);
//            });
//        }

//        private static void ConfigureFileAccessLogEntity(ModelBuilder modelBuilder)
//        {
//            modelBuilder.Entity<FileAccessLog>(entity =>
//            {
//                entity.HasKey(l => l.Id);

//                entity.Property(l => l.FileId)
//                    .HasMaxLength(32)
//                    .IsRequired();

//                entity.HasOne(l => l.File)
//                    .WithMany()
//                    .HasForeignKey(l => l.FileId)
//                    .OnDelete(DeleteBehavior.Cascade);
//            });
//        }

//        private static void ConfigureFileDeletionRecordEntity(ModelBuilder modelBuilder)
//        {
//            modelBuilder.Entity<FileDeletionRecord>(entity =>
//            {
//                entity.HasKey(d => d.Id);

//                entity.Property(d => d.Id)
//                    .HasMaxLength(32)
//                    .IsRequired();

//                entity.Property(d => d.FileId)
//                    .HasMaxLength(32)
//                    .IsRequired();

//                entity.HasOne(d => d.File)
//                    .WithMany()
//                    .HasForeignKey(d => d.FileId)
//                    .OnDelete(DeleteBehavior.Cascade);
//            });
//        }

//        private static void ConfigureFileUserAccessEntity(ModelBuilder modelBuilder)
//        {
//            modelBuilder.Entity<FileUserAccess>(entity =>
//            {
//                entity.HasKey(a => a.Id);

//                entity.Property(a => a.Id)
//                    .HasMaxLength(32)
//                    .IsRequired();

//                entity.Property(a => a.FileId)
//                    .HasMaxLength(32)
//                    .IsRequired();

//                entity.Property(a => a.UserId)
//                    .HasMaxLength(450)
//                    .IsRequired();

//                entity.Property(a => a.AccessLevel)
//                    .IsRequired()
//                    .HasConversion<string>();

//                entity.HasOne(a => a.File)
//                    .WithMany(f => f.UserAccesses)
//                    .HasForeignKey(a => a.FileId)
//                    .OnDelete(DeleteBehavior.Cascade);
//            });
//        }

//        private static void ConfigureFileRoleAccessEntity(ModelBuilder modelBuilder)
//        {
//            modelBuilder.Entity<FileRoleAccess>(entity =>
//            {
//                entity.HasKey(a => a.Id);

//                entity.Property(a => a.Id)
//                    .HasMaxLength(32)
//                    .IsRequired();

//                entity.Property(a => a.FileId)
//                    .HasMaxLength(32)
//                    .IsRequired();

//                entity.Property(a => a.RoleName)
//                    .HasMaxLength(256)
//                    .IsRequired();

//                entity.Property(a => a.AccessLevel)
//                    .IsRequired()
//                    .HasConversion<string>();

//                entity.HasOne(a => a.File)
//                    .WithMany(f => f.RoleAccesses)
//                    .HasForeignKey(a => a.FileId)
//                    .OnDelete(DeleteBehavior.Cascade);
//            });
//        }
//    }
//}
using FileStorage.Application.Domain;
using FileStorage.Application.Domain.Access;
using FileStorage.Application.Domain.Chunked;
using FileStorage.Application.Domain.FileStorage.Application.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Text.Json;

namespace FileStorage.Infrastructure.Persistence
{
    public class FileDbContext : DbContext
    {
        public DbSet<StoredFile> Files { get; set; }
        public DbSet<VideoTranscodingJob> TranscodingJobs { get; set; }
        public DbSet<Thumbnail> Thumbnails { get; set; }
        public DbSet<MasterUploadSession> MasterUploadSessions { get; set; }
        public DbSet<ChunkedUploadSession> ChunkedUploadSessions { get; set; }
        public DbSet<FileAccessPermission> FileAccessPermissions { get; set; }
        public DbSet<FileAccessLog> FileAccessLogs { get; set; }
        public DbSet<FileDeletionRecord> FileDeletionRecords { get; set; }
        public DbSet<ChunkedUploadChunk> ChunkedUploadChunks { get; set; }
        public DbSet<FileUserAccess> FileUserAccesses { get; set; }
        public DbSet<FileRoleAccess> FileRoleAccesses { get; set; }

        public FileDbContext(DbContextOptions<FileDbContext> options) : base(options)
        {
        }

        public static class ValueComparers
        {
            public static readonly ValueComparer<int[]> IntArrayComparer =
                new(
                    (a1, a2) => a1 == a2 || (a1 != null && a2 != null && a1.SequenceEqual(a2)),
                    a => a == null ? 0 : a.Aggregate(0, (hash, item) => HashCode.Combine(hash, item)),
                    a => a == null ? Array.Empty<int>() : a.ToArray()
                );
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ConfigureStoredFileEntity(modelBuilder);
            ConfigureVideoTranscodingJobEntity(modelBuilder);
            ConfigureThumbnailEntity(modelBuilder);
            ConfigureMasterUploadSessionEntity(modelBuilder);
            ConfigureChunkedUploadSessionEntity(modelBuilder);
            ConfigureChunkedUploadChunkEntity(modelBuilder);
            ConfigureFileAccessPermissionEntity(modelBuilder);
            ConfigureFileAccessLogEntity(modelBuilder);
            ConfigureFileDeletionRecordEntity(modelBuilder);
            ConfigureFileUserAccessEntity(modelBuilder);
            ConfigureFileRoleAccessEntity(modelBuilder);
        }

        private static void ConfigureStoredFileEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StoredFile>(entity =>
            {
                entity.HasKey(f => f.FileId);

                entity.Property(f => f.OriginalFileName)
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(f => f.ContentType)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(f => f.SafeFileName)
                    .HasMaxLength(300)
                    .IsRequired();

                entity.Property(f => f.Extension)
                    .HasMaxLength(10)
                    .IsRequired();

                entity.Property(f => f.Status)
                    .HasConversion<string>()
                    .IsRequired();

                entity.Property(f => f.Category)
                    .IsRequired();

                entity.Property(f => f.DefaultAccess)
                    .IsRequired();

                entity.HasMany(f => f.UserAccesses)
                    .WithOne(a => a.File)
                    .HasForeignKey(a => a.FileId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(f => f.RoleAccesses)
                    .WithOne(a => a.File)
                    .HasForeignKey(a => a.FileId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(f => f.TranscodingJobs)
                    .WithOne(j => j.File)
                    .HasForeignKey(j => j.FileId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(f => f.Thumbnails)
                    .WithOne(t => t.File)
                    .HasForeignKey(t => t.FileId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(f => f.AccessPermissions)
                    .WithOne(p => p.File)
                    .HasForeignKey(p => p.FileId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private static void ConfigureVideoTranscodingJobEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<VideoTranscodingJob>(entity =>
            {
                entity.HasKey(j => j.JobId);

                entity.Property(j => j.JobId)
                    .HasMaxLength(32)
                    .IsRequired();

                entity.Property(j => j.FileId)
                    .IsRequired();

                entity.Property(j => j.Status)
                    .IsRequired()
                    .HasConversion<string>();

                entity.Property(j => j.CreatedAt)
                    .IsRequired();

                entity.HasOne(j => j.File)
                    .WithMany(f => f.TranscodingJobs)
                    .HasForeignKey(j => j.FileId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private static void ConfigureThumbnailEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Thumbnail>(entity =>
            {
                entity.HasKey(t => t.ThumbnailId);

                entity.Property(t => t.ThumbnailId)
                    .HasMaxLength(32)
                    .IsRequired();

                entity.Property(t => t.FileId)
                    .IsRequired();

                entity.Property(t => t.ThumbnailPath)
                    .HasMaxLength(500)
                    .IsRequired();

                entity.HasOne(t => t.File)
                    .WithMany(f => f.Thumbnails)
                    .HasForeignKey(t => t.FileId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private static void ConfigureMasterUploadSessionEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MasterUploadSession>(entity =>
            {
                entity.HasKey(m => m.Id);

                entity.Property(m => m.Status)
                    .IsRequired()
                    .HasConversion<string>();

                entity.HasMany(m => m.UploadSessions)
                    .WithOne(u => u.MasterUploadSession)
                    .HasForeignKey(u => u.MasterUploadSessionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private static void ConfigureChunkedUploadSessionEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ChunkedUploadSession>(entity =>
            {
                entity.HasKey(e => e.SessionId);

                entity.Property(e => e.OriginalFileName)
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(e => e.SafeFileName)
                    .HasMaxLength(255);

                entity.Property(e => e.ContentType)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.RelativePath)
                    .HasMaxLength(500);

                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasConversion<string>();

                entity.Property(e => e.MissingChunks)
                    .HasConversion(
                        v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                        v => JsonSerializer.Deserialize<int[]>(v, (JsonSerializerOptions)null) ?? Array.Empty<int>())
                    .Metadata.SetValueComparer(ValueComparers.IntArrayComparer);

                entity.HasOne(e => e.MasterUploadSession)
                    .WithMany(m => m.UploadSessions)
                    .HasForeignKey(e => e.MasterUploadSessionId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.File)
                    .WithMany()
                    .HasForeignKey(e => e.FileId);

                entity.HasMany(e => e.Chunks)
                    .WithOne(c => c.Session)
                    .HasForeignKey(c => c.SessionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private static void ConfigureChunkedUploadChunkEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ChunkedUploadChunk>(entity =>
            {
                entity.HasKey(c => c.Id);

                entity.Property(c => c.ChunkHash)
                    .HasMaxLength(128);

                entity.Property(c => c.FilePath)
                    .HasMaxLength(500);

                entity.HasOne(c => c.Session)
                    .WithMany(s => s.Chunks)
                    .HasForeignKey(c => c.SessionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private static void ConfigureFileAccessPermissionEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FileAccessPermission>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.Property(p => p.AccessToken)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(p => p.GrantedTo)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.HasOne(p => p.File)
                    .WithMany(f => f.AccessPermissions)
                    .HasForeignKey(p => p.FileId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private static void ConfigureFileAccessLogEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FileAccessLog>(entity =>
            {
                entity.HasKey(l => l.Id);

                entity.Property(l => l.FileId)
                    .IsRequired();

                entity.Property(l => l.AccessToken)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(l => l.IpAddress)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(l => l.UserAgent)
                    .HasMaxLength(100);

                entity.HasOne(l => l.File)
                    .WithMany()
                    .HasForeignKey(l => l.FileId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private static void ConfigureFileDeletionRecordEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FileDeletionRecord>(entity =>
            {
                entity.HasKey(d => d.Id);

                entity.Property(d => d.Id)
                    .HasMaxLength(32)
                    .IsRequired();

                entity.Property(d => d.FileId)
                    .IsRequired();

                entity.Property(d => d.FileName)
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(d => d.DeletedBy)
                    .HasMaxLength(100);

                entity.HasOne(d => d.File)
                    .WithMany()
                    .HasForeignKey(d => d.FileId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private static void ConfigureFileUserAccessEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FileUserAccess>(entity =>
            {
                entity.HasKey(a => a.Id);

                entity.Property(a => a.Id)
                    .HasMaxLength(32)
                    .IsRequired();

                entity.Property(a => a.FileId)
                    .IsRequired();

                entity.Property(a => a.UserId)
                    .HasMaxLength(450)
                    .IsRequired();

                entity.Property(a => a.AccessLevel)
                    .IsRequired()
                    .HasConversion<string>();

                entity.HasOne(a => a.File)
                    .WithMany(f => f.UserAccesses)
                    .HasForeignKey(a => a.FileId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private static void ConfigureFileRoleAccessEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FileRoleAccess>(entity =>
            {
                entity.HasKey(a => a.Id);

                entity.Property(a => a.Id)
                    .HasMaxLength(32)
                    .IsRequired();

                entity.Property(a => a.FileId)
                    .IsRequired();

                entity.Property(a => a.RoleName)
                    .HasMaxLength(256)
                    .IsRequired();

                entity.Property(a => a.AccessLevel)
                    .IsRequired()
                    .HasConversion<string>();

                entity.HasOne(a => a.File)
                    .WithMany(f => f.RoleAccesses)
                    .HasForeignKey(a => a.FileId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
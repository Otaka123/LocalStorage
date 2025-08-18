
using Microsoft.Net.Http.Headers;
using System.IO;


namespace FileStorage.Application.Contracts.DTOs.File.Result
    {
        /// <summary>
        /// Represents a file stream response with metadata and proper resource disposal
        /// </summary>
        public record FileStreamResponse(
            Stream Stream,
            string FileName,
            string ContentType,
            long? FileSize = null,
            DateTimeOffset? LastModified = null,
            string? ETag = null,
            bool IsPartial = false,
            RangeItemHeaderValue? Range = null
        ) : IDisposable
        {
            /// <summary>
            /// Gets the file name with extension
            /// </summary>
            public string FileName { get; } = FileName;

            /// <summary>
            /// Gets the MIME content type of the file
            /// </summary>
            public string ContentType { get; } = ContentType;

            /// <summary>
            /// Gets the file size in bytes (if known)
            /// </summary>
            public long? FileSize { get; } = FileSize;

            /// <summary>
            /// Gets the last modified date (if known)
            /// </summary>
            public DateTimeOffset? LastModified { get; } = LastModified;

            /// <summary>
            /// Gets the ETag for cache validation (if available)
            /// </summary>
            public string? ETag { get; } = ETag;

            /// <summary>
            /// Indicates if this is a partial content response
            /// </summary>
            public bool IsPartial { get; } = IsPartial;

            /// <summary>
            /// The range being returned (for partial content)
            /// </summary>
            public RangeItemHeaderValue? Range { get; } = Range;

            /// <summary>
            /// Disposes the underlying stream
            /// </summary>
            public void Dispose()
            {
                Stream?.Dispose();
                GC.SuppressFinalize(this);
            }

            /// <summary>
            /// Finalizer as safety net
            /// </summary>
            ~FileStreamResponse()
            {
                Dispose();
            }

            /// <summary>
            /// Creates a response for partial content
            /// </summary>
            public static FileStreamResponse CreatePartial(
                Stream stream,
                string fileName,
                string contentType,
                RangeItemHeaderValue? range,
                long fileSize,
                DateTimeOffset lastModified,
                string eTag)
            {
                return new FileStreamResponse(
                    stream,
                    fileName,
                    contentType,
                    fileSize,
                    lastModified,
                    eTag,
                    true,
                    range);
            }
        }
    }


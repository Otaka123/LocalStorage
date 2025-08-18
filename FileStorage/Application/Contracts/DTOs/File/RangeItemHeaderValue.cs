using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.File
{
    using System;

    namespace FileStorage.Application.Contracts.DTOs.File.Result
    {
        /// <summary>
        /// Represents a byte range for partial content requests
        /// </summary>
        public record RangeItemHeaderValue(long? From, long? To)
        {
            /// <summary>
            /// Gets the start position of the range (null indicates from start)
            /// </summary>
            public long? From { get; } = From;

            /// <summary>
            /// Gets the end position of the range (null indicates to end)
            /// </summary>
            public long? To { get; } = To;

            /// <summary>
            /// Gets the length of the range (if both From and To are specified)
            /// </summary>
            public long? Length => (From.HasValue && To.HasValue) ? To - From + 1 : null;

            /// <summary>
            /// Formats the range as a content range header value
            /// </summary>
            public string ToContentRangeHeader(long totalLength)
            {
                return $"bytes {From}-{To}/{totalLength}";
            }

            public static bool TryParse(string rangeHeader, out RangeItemHeaderValue? range)
            {
                range = null;
                if (string.IsNullOrWhiteSpace(rangeHeader))
                    return false;

                try
                {
                    var parts = rangeHeader.Replace("bytes=", "").Split('-');
                    if (parts.Length != 2)
                        return false;

                    long? from = string.IsNullOrEmpty(parts[0]) ? null : long.Parse(parts[0]);
                    long? to = string.IsNullOrEmpty(parts[1]) ? null : long.Parse(parts[1]);

                    range = new RangeItemHeaderValue(from, to);
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Net.Http.Headers;

namespace FileStorage.Application.Common.Extensions
{
    public static class RangeExtensions
    {
        public static string ToContentRangeHeader(this RangeItemHeaderValue range, long totalLength)
        {
            var from = range.From ?? 0;
            var to = range.To ?? totalLength - 1;
            return $"bytes {from}-{to}/{totalLength}";
        }
    }
}

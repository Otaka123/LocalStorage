using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.File.Resalt
{

    public class StorageCapacity
    {
        public long UsedBytes { get; set; }
        public long TotalAvailableBytes { get; set; }
        public double UsagePercentage =>
            TotalAvailableBytes > 0 ?
            (UsedBytes * 100.0) / TotalAvailableBytes : 0;
    }
}

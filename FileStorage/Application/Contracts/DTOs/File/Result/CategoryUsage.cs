using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.File.Resalt
{

    public class CategoryUsage
    {
        public FileCategory Category { get; set; }
        public long UsedBytes { get; set; }
        public int FileCount { get; set; }
    }

}

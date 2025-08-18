using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.File.Resalt
{
    public class UserUsage
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public long UsedBytes { get; set; }
        public int FileCount { get; set; }
    }
}

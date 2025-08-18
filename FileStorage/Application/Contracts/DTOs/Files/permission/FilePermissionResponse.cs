using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.Files.permission
{
    public class FilePermissionResponse
    {
        public string FileId { get; set; }
        public AccessLevel DefaultAccess { get; set; }
        public Dictionary<string, AccessLevel> UserAccess { get; set; }
        public Dictionary<string, AccessLevel> RoleAccess { get; set; }
        public DateTime? LastModified { get; set; }
        public string ModifiedBy { get; set; }
    }
}

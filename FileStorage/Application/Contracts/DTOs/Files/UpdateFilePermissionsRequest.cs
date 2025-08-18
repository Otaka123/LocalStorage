using FileStorage.Application.Contracts.DTOs.Files.permission;
using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.Files
{
    public class UpdateFilePermissionsRequest
    {
        public AccessLevel DefaultAccess { get; set; } = AccessLevel.None;
        public Dictionary<string, AccessLevel>? UserAccess { get; set; }
        public Dictionary<string, AccessLevel>? RoleAccess { get; set; }
        public List<TemporaryAccess>? TemporaryAccess { get; set; }
    }
}

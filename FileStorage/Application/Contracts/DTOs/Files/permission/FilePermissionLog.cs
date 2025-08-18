using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.Files.permission
{
    public class FilePermissionLog
    {
        public int Id { get; set; }
        public string FileId { get; set; }
        public string OldPermissions { get; set; }
        public string NewPermissions { get; set; }
        public DateTime ChangedAt { get; set; }
        public string ChangedBy { get; set; }
        public string Reason { get; set; }
    }
}

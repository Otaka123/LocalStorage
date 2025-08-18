using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Infrastructure.Settings.Storage
{
    public class FilePermissionSettings
    {
        public bool CanRead { get; set; }
        public bool CanWrite { get; set; }
        public bool CanDelete { get; set; }
        public bool CanShare { get; set; }
        public bool IsPublic { get; set; } = false;
        public List<string>? AllowedUserIds { get; set; }
        public List<string>? AllowedRoles { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool IsValid()
        {
            // Basic validation logic
            if (!CanRead && (CanWrite || CanDelete || CanShare))
                return false; // Can't have write/delete/share without read

            if (AllowedUserIds?.Count > 100)
                return false; // Too many user IDs

            if (AllowedRoles?.Count > 20)
                return false; // Too many role IDs

            return true;
        }
    }

}


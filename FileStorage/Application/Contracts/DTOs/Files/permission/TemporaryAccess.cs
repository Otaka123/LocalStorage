using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.Files.permission
{
    public class TemporaryAccess
    {
        public string? UserId { get; set; }
        public string? RoleId { get; set; }
        public TimeSpan Duration { get; set; }
    }
}

using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Domain.Access
{
    public class FileUserAccess
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        [ForeignKey("File")]
        public Guid FileId { get; set; }
        public StoredFile File { get; set; }

        public string UserId { get; set; } = default!;
        public AccessLevel AccessLevel { get; set; }
        public FileUserAccess()
        {
            
        }
    }

}

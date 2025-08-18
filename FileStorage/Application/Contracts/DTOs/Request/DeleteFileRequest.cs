using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.Request
{
    public class DeleteFileRequest
    {
        [Required]
        public string DeletedBy { get; set; } = null!;

        public FileDeletionReason Reason { get; set; } = FileDeletionReason.Unknown;
    }
}

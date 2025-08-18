using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs.Files
{
    public class FailedUpload
    {
        public string FileName { get; set; }
        public long FileSize { get; set; }
        public string ErrorMessage { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.DTOs
{
    public record class FileBase
    {
        public string FileId { get; set; }
        public Stream File { get; set; }
        public string ContentType { get; set; }
        public long FileSize { get; set; }
        public string OriginalFileName { get; set; }
        //public Dictionary<string, object> Metadata { get; set; }



    }
}

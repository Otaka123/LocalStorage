using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Common
{
    public class ZipDownloadException : Exception
    {
        public ZipDownloadException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}

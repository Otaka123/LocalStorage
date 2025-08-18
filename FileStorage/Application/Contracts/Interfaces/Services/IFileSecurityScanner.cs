using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.Interfaces.Services
{
    public interface IFileSecurityScanner
    {
        Task ScanAsync(Stream fileStream);
    }

}

using FileStorage.Application.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.Interfaces
{
    public interface IStoredFileRepository
    {
        Task<StoredFile> GetByIdAsync(Guid id);
        Task<StoredFile> GetByFileIdAsync(Guid fileId);
        Task<IEnumerable<StoredFile>> GetAllAsync();
        Task<bool> AddAsync(StoredFile file);
        Task<bool> UpdateAsync(StoredFile file);
        Task DeleteAsync(Guid id);
        //Task DeleteAsync(string id);

        Task<bool> ExistsAsync(Guid fileId);
    }
}

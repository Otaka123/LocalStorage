using Common.Application.Contracts.interfaces;
using FileStorage.Application.Contracts.Interfaces;
using FileStorage.Application.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Polly.Retry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Infrastructure.Persistence.Repositories
{
    public class StoredFileRepository : IStoredFileRepository
    {
        private readonly FileDbContext _context;
        private readonly IAppLogger<StoredFileRepository> _logger;

        public StoredFileRepository(FileDbContext context,
       IAppLogger<StoredFileRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<bool> AddAsync(StoredFile file)
        {
            await _context.Files.AddAsync(file);
           var result=   await _context.SaveChangesAsync();
            return result > 0; // Return true if at least one record was added
        }

        public async Task DeleteAsync(Guid id)
        {
            var file = await GetByIdAsync(id);
            if (file != null)
            {
                _context.Files.Remove(file);
                await _context.SaveChangesAsync();
            }
        }
        //public async Task DeleteAsync(string id)
        //{
        //    var file = await GetByFileIdAsync(id);
        //    if (file != null)
        //    {
        //        _context.Files.Remove(file);
        //        await _context.SaveChangesAsync();
        //    }
        //}

        public async Task<StoredFile> GetByIdAsync(Guid id)
        {
            return await _context.Files.FindAsync(id);
        }

        public async Task<StoredFile> GetByFileIdAsync(Guid fileId)
        {
            return await _context.Files.FirstOrDefaultAsync(f => f.FileId == fileId);
        }

        public async Task<IEnumerable<StoredFile>> GetAllAsync()
        {
            return await _context.Files.ToListAsync();
        }

        public async Task<bool> UpdateAsync(StoredFile file)
        {
            _context.Files.Update(file);
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }// Return true if at least one record was added        }

        public async Task<bool> ExistsAsync(Guid fileId)
        {
            return await _context.Files.AnyAsync(f => f.FileId == fileId);
        }

      
    }
}
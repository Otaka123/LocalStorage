using FileStorage.Application.Contracts.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.Interfaces.Services
{
    public interface IFileDeleteService
    {
        Task<RequestResponse<bool>> DeleteFileByIDAsync(
            Guid fileId,
            string deletedBy,
            FileDeletionReason reason,
            CancellationToken cancellationToken = default);

        //Task<RequestResponse<bool>> DeleteFileByPathAsync(
        //    string relativePath,
        //    string deletedBy,
        //    FileDeletionReason reason,
        //    CancellationToken cancellationToken = default);

        Task<RequestResponse<bool>> SoftDeleteFileByIDAsync(
            Guid fileId,
            string deletedBy,
            FileDeletionReason reason,
            CancellationToken cancellationToken = default);
        Task DeleteFilesAsync(
     IReadOnlyCollection<Guid> fileIds,
     string deletedByUserId,
     CancellationToken cancellationToken);
    }
}

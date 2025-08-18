using Common.Application.Contracts.Events.Files;
using FileStorage.Application.Contracts.Interfaces.Services;
using MassTransit;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.EventHandlers
{

    public class DeleteFilesIntegrationEventConsumer : IConsumer<DeleteFilesIntegrationEvent>
    {
        private readonly IFileDeleteService _fileService; // الخدمة التي تدير رفع وحذف الملفات
        private readonly ILogger<DeleteFilesIntegrationEventConsumer> _logger;

        public DeleteFilesIntegrationEventConsumer(
            IFileDeleteService fileService,
            ILogger<DeleteFilesIntegrationEventConsumer> logger)
        {
            _fileService = fileService;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<DeleteFilesIntegrationEvent> context)
        {
            var fileIds = context.Message.FileIds;
            var deleteby = context.Message.DeleteByUserId;
            using (_logger.BeginScope("Deleting {Count} files", fileIds.Count))
            {
                try
                {
                    _logger.LogInformation("Starting deletion of files: {FileIds}", string.Join(", ", fileIds));

                    // هنا منطق الحذف الفعلي
                    await _fileService.DeleteFilesAsync(fileIds, deleteby, context.CancellationToken);

                    _logger.LogInformation("Files deleted successfully");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error deleting files: {FileIds}", string.Join(", ", fileIds));
                    throw; // عشان الـ Retry شغال لو فيه مشكلة مؤقتة
                }
            }
        }
    }
}

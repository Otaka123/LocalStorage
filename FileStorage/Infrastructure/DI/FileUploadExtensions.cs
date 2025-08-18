using FileStorage.Application.Contracts;
using FileStorage.Application.Contracts.Interfaces;
using FileStorage.Application.Contracts.Interfaces.Services;
using FileStorage.Application.Contracts.Interfaces.Services.File;
using FileStorage.Application.Features.Commands.FileManagement.Command.Update.File.Validator;
using FileStorage.Infrastructure.Persistence;
using FileStorage.Infrastructure.Persistence.Repositories;
using FileStorage.Infrastructure.Service.Chunked;
using FileStorage.Infrastructure.Service.FileStorage;
using FileStorage.Infrastructure.Service.Helper;
using FileStorage.Infrastructure.Service.Validation;
using FileStorage.Infrastructure.Service.Video;
using FileStorage.Infrastructure.Settings.SettingsValidation;
using FileStorage.Infrastructure.Settings.Storage;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
namespace FileStorage.Infrastructure.DI
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddFileStorageServices(this IServiceCollection services)
        {
            services.AddScoped<IChunkedUploadService, ChunkedUploadService>();
            services.AddScoped<IFileDeleteService, FileDeleteService>();
            services.AddScoped<IFileDownloadService, FileDownloadService>();
            services.AddScoped<IFileStorageService, FileStorageService>();
            services.AddScoped<IFileUploadService, FileUploadService>();
            services.AddScoped<IFileValidator, FileValidator>();
            services.AddScoped<IVideoProcessingService, VideoProcessingService>();
            services.AddScoped<IVideoStreamingService, VideoStreamingService>();
            services.AddScoped<IChunkedUploadService, ChunkedUploadService>();
            services.AddScoped<IStoredFileRepository, StoredFileRepository>();
            services.AddScoped<ISecureFileAccessService, SecureFileAccessService>();
            services.AddValidatorsFromAssemblyContaining<UpdateFileCommandValidator>();

            services.AddScoped<IFileSecurityScanner, FileSecurityScanner>();
            services.AddScoped<IFileValidator, FileValidator>();
            services.AddScoped<IFileStorageService, FileStorageService>();
            services.AddScoped<IFileMetadataExtractor, FileMetadataExtractor>();

            return services;
        }
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            AddFileStorageServices(services);
            // تسجيل الـMediatR handlers
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            });

            return services;
        }
        public static IServiceCollection AddFileStorageConfig(
            this IServiceCollection services,
            IConfiguration configuration )
        {
            services.AddDbContext<FileDbContext>((sp, options) =>
            {
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions =>
                    {
                        sqlOptions.MigrationsAssembly(typeof(FileDbContext).Assembly.FullName);
                        //sqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(30), null);
                    });
            }
            );

            //var config = ConfigurationLoader.LoadMerged(externalConfig);
            services.Configure<FileStorageSettings>(
                      configuration.GetSection("FileStorageSettings"));

            services.Configure<FileValidationSettings>(
                configuration.GetSection("FileValidationSettings"));

            services.Configure<ImageValidationSettings>(
                configuration.GetSection("ImageSettings"));
            services.Configure<ChunkedUploadSettings>(
                configuration.GetSection("ChunkedUploadSettings"));
            //services.AddAutoMapper(typeof(FileUploadProfile).Assembly);

            services.AddSingleton<IFileSignatureValidator, FileSignatureValidator>();
            services.AddSingleton<IValidateOptions<FileStorageSettings>, FileStorageSettingsValidation>(); 
            services.AddSingleton<IValidateOptions<FileValidationSettings>, FileValidationSettingsValidation>();
           


            return services;
        }
    }
}


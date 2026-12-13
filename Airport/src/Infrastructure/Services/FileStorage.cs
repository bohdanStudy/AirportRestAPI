using Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Services
{
    public class FileStorage : IFileStorage
    {
        private readonly ILogger<FileStorage> _logger;

        public FileStorage(ILogger<FileStorage> logger)
        {
            _logger = logger;
        }
        public Task UploadAsync(Stream stream, string path, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Uploading file to path: {Path}", path);
            return Task.CompletedTask;
        }
    }
}

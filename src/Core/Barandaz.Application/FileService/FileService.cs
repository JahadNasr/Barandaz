using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.FileService
{
    public class LocalFileStorageService : IFileService
    {
        private readonly string _storagePath;

        public LocalFileStorageService(IWebHostEnvironment environment)
        {
            _storagePath = Path.Combine(
                environment.ContentRootPath,
                "Storage",
                "OfferingAttachments"
            );
        }

        public Task DeleteFileAsync(string filePath, CancellationToken ct = default)
        {
            if(File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            return Task.CompletedTask;
        }

        public async Task<(string storedFileName, string filePath)> SaveAsync(
            IFormFile file,
            CancellationToken cancellationToken = default)
        {
            Directory.CreateDirectory(_storagePath);

            var extension = Path.GetExtension(file.FileName);

            var storedFileName = $"{Guid.NewGuid():N}{extension}";

            var filePath = Path.Combine(_storagePath, storedFileName);

            await using var stream = new FileStream(
                filePath,
                FileMode.CreateNew,
                FileAccess.Write
            );

            await file.CopyToAsync(stream, cancellationToken);

            return (storedFileName, filePath);
        }
    }
}

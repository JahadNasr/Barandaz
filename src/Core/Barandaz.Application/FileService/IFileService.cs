using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.FileService
{
    public interface IFileService
    {
        Task<(string storedFileName, string filePath)> SaveAsync(IFormFile file , CancellationToken ct = default);
        Task DeleteFileAsync(string filePath, CancellationToken ct = default);
    }
}

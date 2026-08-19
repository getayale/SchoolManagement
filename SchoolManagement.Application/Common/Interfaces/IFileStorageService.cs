using Microsoft.AspNetCore.Http;

namespace SchoolManagement.Application.Common.Interfaces;

public interface IFileStorageService
{
    Task<string> SaveAsync(
        IFormFile file,
        string folder,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        string filePath,
        CancellationToken cancellationToken = default);
}
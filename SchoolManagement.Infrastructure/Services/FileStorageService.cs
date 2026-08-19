using Microsoft.AspNetCore.Http;
using SchoolManagement.Application.Common.Interfaces;

namespace SchoolManagement.Infrastructure.Services;

public class FileStorageService : IFileStorageService
{
    private readonly string _uploadRoot;

    public FileStorageService()
    {
        _uploadRoot = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            "uploads");
    }

    public async Task<string> SaveAsync(
        IFormFile file,
        string folder,
        CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
        {
            throw new ArgumentException(
                "File is required.");
        }

        var directory = Path.Combine(
            _uploadRoot,
            folder);

        Directory.CreateDirectory(directory);

        var extension =
    Path.GetExtension(file.FileName)
        .ToLowerInvariant();

       var fileName =
    $"{Guid.NewGuid()}{extension}";

        var filePath =
            Path.Combine(directory, fileName);

        await using var stream =
            new FileStream(
                filePath,
                FileMode.Create);

        await file.CopyToAsync(
            stream,
            cancellationToken);

        return Path.Combine(
            "uploads",
            folder,
            fileName)
            .Replace("\\", "/");
    }

    public Task DeleteAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            filePath);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }
}
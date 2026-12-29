using IAMS.Api.Common;
using IAMS.Api.DTOs;

namespace IAMS.Api.Services;

// Saves uploaded files on disk, outside the public website folder.
public class FileStorageService
{
    private static readonly string[] AllowedExtensions = [".pdf", ".doc", ".docx", ".ppt", ".pptx", ".png", ".jpg", ".jpeg", ".zip", ".txt", ".mp4"];
    private readonly IWebHostEnvironment _environment;

    public FileStorageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<string?> SaveAsync(IFormFile? file, string folder)
    {
        if (file == null || file.Length == 0)
        {
            return null;
        }

        if (file.Length > 10 * 1024 * 1024)
        {
            throw new AppException("File must be 10 MB or smaller.");
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            throw new AppException("This file type is not allowed.");
        }

        var uploads = Path.Combine(_environment.ContentRootPath, "uploads", folder);
        Directory.CreateDirectory(uploads);

        var storedName = Guid.NewGuid().ToString("N") + extension;
        var fullPath = Path.Combine(uploads, storedName);
        await using var stream = File.Create(fullPath);
        await file.CopyToAsync(stream);

        return Path.Combine("uploads", folder, storedName).Replace("\\", "/");
    }

    public FileDownloadDto Read(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath) || relativePath.Contains(".."))
        {
            throw new AppException("File was not found.", 404);
        }

        var root = Path.GetFullPath(Path.Combine(_environment.ContentRootPath, "uploads"));
        var fullPath = Path.GetFullPath(Path.Combine(_environment.ContentRootPath, relativePath.Replace("/", Path.DirectorySeparatorChar.ToString())));
        if (!fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase) || !File.Exists(fullPath))
        {
            throw new AppException("File was not found.", 404);
        }

        return new FileDownloadDto
        {
            Bytes = File.ReadAllBytes(fullPath),
            FileName = Path.GetFileName(fullPath),
            ContentType = "application/octet-stream"
        };
    }
}

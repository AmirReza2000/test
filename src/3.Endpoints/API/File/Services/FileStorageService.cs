using Zamin.Core.Domain.Exceptions;

namespace testi.Endpoints.API.File.Services;

public class FileStorageService : IFileStorageService
{
    private readonly IWebHostEnvironment _environment;

    private readonly List<string> _allowedImageExtensions = new() { ".jpg", ".jpeg", ".png", ".gif" };
    private readonly List<string> _allowedVideoExtensions = new() { ".mp4", ".mov", ".avi", ".mkv" };

    private const long MaxImageSizeMB = 5;  // حداکثر 5 مگابایت
    private const long MaxVideoSizeMB = 50; // حداکثر 50 مگابایت

    public FileStorageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<string> SaveFileAsync(IFormFile file, MediaType mediaType)
    {
        if (file == null || file.Length == 0)
            throw new InvalidEntityStateException("فایل معتبر نیست.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        ValidateFile(file, extension, mediaType);

        var folderName = GetFolderName(mediaType);
        var uploadsFolder = Path.Combine(_environment.ContentRootPath, folderName);

        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

        var uniqueFileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return Path.Combine(folderName, uniqueFileName).Replace("\\", "/");
    }

    private void ValidateFile(IFormFile file, string extension, MediaType mediaType)
    {
        if (mediaType == MediaType.Image)
        {
            if (!_allowedImageExtensions.Contains(extension))
                throw new InvalidEntityStateException("فرمت تصویر مجاز نیست.");
            if (file.Length > MaxImageSizeMB * 1024 * 1024)
                throw new InvalidEntityStateException($"حجم تصویر نباید بیشتر از {MaxImageSizeMB} مگابایت باشد.");
        }
        else if (mediaType == MediaType.Video)
        {
            if (!_allowedVideoExtensions.Contains(extension))
                throw new InvalidEntityStateException("فرمت ویدیو مجاز نیست.");
            if (file.Length > MaxVideoSizeMB * 1024 * 1024)
                throw new InvalidEntityStateException($"حجم ویدیو نباید بیشتر از {MaxVideoSizeMB} مگابایت باشد.");
        }
    }

    private string GetFolderName(MediaType mediaType)
    {
        return mediaType switch
        {
            MediaType.Image => Path.Combine("uploads", "images"),
            MediaType.Video => Path.Combine("uploads", "videos"),
            _ => throw new InvalidEntityStateException("نوع فایل پشتیبانی نمی‌شود.")
        };
    }
    public bool DeleteFile(string relativePath, MediaType mediaType)
    {
        var folderName = GetFolderName(mediaType);
        var fullPath = Path.Combine(_environment.ContentRootPath, folderName, relativePath);

        if (!System.IO.File.Exists(fullPath))
            return false;

        System.IO.File.Delete(fullPath);
        return true;
    }

    public IEnumerable<string> GetAllFiles(MediaType mediaType)
    {
        var folderName = GetFolderName(mediaType);
        var fullPath = Path.Combine(_environment.ContentRootPath, folderName);

        if (!Directory.Exists(fullPath))
            return Enumerable.Empty<string>();

        var files = Directory.GetFiles(fullPath);

        // برگردوندن مسیر نسبی برای نمایش در API
        return files.Select(f =>
            Path.Combine(folderName, Path.GetFileName(f))
                .Replace("\\", "/"));
    }
}

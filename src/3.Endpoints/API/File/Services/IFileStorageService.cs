using Zamin.Extensions.DependencyInjection.Abstractions;

namespace testi.Endpoints.API.File.Services;

public interface IFileStorageService : IScopeLifetime
{
    Task<string> SaveFileAsync(IFormFile file, MediaType mediaType);
    bool DeleteFile(string relativePath, MediaType mediaType);
    IEnumerable<string> GetAllFiles(MediaType mediaType);
}

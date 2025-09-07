using testi.Core.Domain.Users.ValueObjects;
using testi.Endpoints.API.File.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zamin.Core.Domain.Exceptions;
using Zamin.EndPoints.Web.Controllers;

namespace testi.Endpoints.API.File;

[Route("api/[controller]")]
public sealed class FileController : BaseController
{
    private readonly IFileStorageService _fileStorageService;
    private readonly IWebHostEnvironment _environment;
    public FileController(IFileStorageService fileStorageService, IWebHostEnvironment environment)
    {
        _fileStorageService = fileStorageService;
        _environment = environment;
    }

    [HttpPost("upload-image")]
    [Authorize(Roles = Role.Administrator)]
    public async Task<IActionResult> UploadImage(IFormFile file)
    {
        try
        {
            var filePath = await _fileStorageService.SaveFileAsync(file, MediaType.Image);
            return Ok(new { filePath });
        }
        catch (InvalidEntityStateException ex)
        {
            return BadRequest(ex.Message);

        }
        catch (Exception ex)
        {
            throw ex;

        }

    }

    [HttpPost("upload-video")]
    [Authorize(Roles = Role.Administrator)]
    public async Task<IActionResult> UploadVideo(IFormFile file)
    {
        try
        {
            var filePath = await _fileStorageService.SaveFileAsync(file, MediaType.Video);
            return Ok(new { filePath });
        }
        catch (InvalidEntityStateException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            throw ex;

        }
    }
    [HttpGet("{mediaType}/{fileName}")]
    public IActionResult GetFile(string mediaType, string fileName)
    {
        string? folderPath = mediaType.ToLower() switch
        {
            "image" => Path.Combine(_environment.ContentRootPath, "uploads", "images"),
            "video" => Path.Combine(_environment.ContentRootPath, "uploads", "videos"),
            _ => null
        };

        if (folderPath == null)
            return BadRequest("نوع فایل معتبر نیست.");

        var filePath = Path.Combine(folderPath, fileName);
        if (!System.IO.File.Exists(filePath))
            return NotFound("فایل پیدا نشد.");

        var contentType = GetContentType(filePath);
        var fileBytes = System.IO.File.ReadAllBytes(filePath);

        return File(fileBytes, contentType);
    }


    [HttpDelete("delete")]
    [Authorize(Roles = Role.Administrator)]
    public IActionResult DeleteFile([FromQuery] string fileName, [FromQuery] string mediaType)
    {
        MediaType folderPath = mediaType.ToLower() switch
        {
            "image" => MediaType.Image,
            "video" => MediaType.Video,
            _ => 0
        };

        if (folderPath == 0)
            return BadRequest("نوع فایل معتبر نیست.");

        var deleted = _fileStorageService.DeleteFile(fileName, folderPath);
        if (!deleted)
            return NotFound("فایل پیدا نشد یا قبلاً حذف شده است.");

        return Ok("فایل با موفقیت حذف شد.");
    }

    [HttpGet("all-images")]
    public IActionResult GetAllImages()
    {
        var files = _fileStorageService.GetAllFiles(MediaType.Image);
        return Ok(files);
    }

    [HttpGet("all-videos")]
    public IActionResult GetAllVideos()
    {
        var files = _fileStorageService.GetAllFiles(MediaType.Video);
        return Ok(files);
    }
    private string GetContentType(string path)
    {
        var provider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
        if (!provider.TryGetContentType(path, out var contentType))
        {
            contentType = "application/octet-stream";
        }
        return contentType;
    }
}

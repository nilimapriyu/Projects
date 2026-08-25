using System.ComponentModel.DataAnnotations;
using BE.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace BE.Controllers;

public class ImageUploadModel
{
    [Required]
    public IFormFile File { get; set; } = null!;
}

[ApiController]
[Route("api/[controller]")]
public class UploadsController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;

    public UploadsController(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    [HttpGet("/uploads/{fileName}")]
    [AllowAnonymous]
    public IActionResult GetUploadedFile(string fileName)
    {
        var rootPath = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var filePath = Path.Combine(rootPath, "uploads", fileName);

        if (!System.IO.File.Exists(filePath))
        {
            return NotFound();
        }

        var ext = Path.GetExtension(filePath).ToLowerInvariant();
        var contentType = ext switch
        {
            ".png" => "image/png",
            ".jpg" => "image/jpeg",
            ".jpeg" => "image/jpeg",
            ".gif" => "image/gif",
            _ => "application/octet-stream"
        };

        return PhysicalFile(filePath, contentType);
    }

    [HttpPost("image")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadImage([FromForm] ImageUploadModel model)
    {
        if (model == null || model.File == null || model.File.Length == 0)
        {
            return BadRequest(new { message = "No file uploaded" });
        }

        var file = model.File;
        var extension = Path.GetExtension(file.FileName).ToLower();
        if (!Constants.UploadSettings.AllowedExtensions.Contains(extension))
        {
            return BadRequest(new { message = $"Invalid file type. Allowed: {string.Join(", ", Constants.UploadSettings.AllowedExtensions)}" });
        }

        if (file.Length > Constants.UploadSettings.MaxFileSizeBytes)
        {
            return BadRequest(new { message = $"File exceeds size limit. Maximum allowed is {Constants.UploadSettings.MaxFileSizeBytes / 1024 / 1024}MB." });
        }

        var rootPath = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var uploadsFolder = Path.Combine(rootPath, "uploads");
        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        var uniqueFileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var request = HttpContext.Request;
        var fileUrl = $"{request.Scheme}://{request.Host}/uploads/{uniqueFileName}";

        return Ok(new { url = fileUrl, fileName = uniqueFileName });
    }
}

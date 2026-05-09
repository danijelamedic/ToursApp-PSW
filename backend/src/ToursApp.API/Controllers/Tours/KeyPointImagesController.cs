using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ToursApp.API.Controllers.Tours;

[ApiController]
[Route("api/tours/keypoint-images")]
public class KeyPointImagesController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;

    public KeyPointImagesController(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    [HttpPost]
    [Authorize(Roles = "Guide")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Upload(IFormFile image)
    {
        if (image == null || image.Length == 0)
        {
            return BadRequest("Image is required.");
        }

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest("Only jpg, jpeg, png and webp images are allowed.");
        }

        var imagesFolder = Path.Combine(_environment.WebRootPath, "images");

        if (!Directory.Exists(imagesFolder))
        {
            Directory.CreateDirectory(imagesFolder);
        }

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(imagesFolder, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await image.CopyToAsync(stream);

        var imageUrl = $"/images/{fileName}";

        return Ok(new { imageUrl });
    }
}
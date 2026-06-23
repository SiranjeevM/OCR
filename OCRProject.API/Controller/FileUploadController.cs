using Microsoft.AspNetCore.Mvc;
using OCRProject.API.Services;

namespace OCRProject.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FileUploadController : ControllerBase
{
    private readonly IOcrService _ocrService;

    public FileUploadController(IOcrService ocrService)
    {
        _ocrService = ocrService;
    }
    [HttpPost]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("No file selected");
        }

        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", file.FileName);//Returns current project path.Combines paths safely.
        using var stream = new FileStream(filePath, FileMode.Create);//Used to write/read files.(FileMode.Create,Create new file)
        await file.CopyToAsync(stream);//Copies uploaded file content into the FileStream.

        var extractedText = _ocrService.ExtractText(filePath);

        return Ok(extractedText);
    }
}
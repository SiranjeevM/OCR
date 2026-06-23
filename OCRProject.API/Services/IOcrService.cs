namespace OCRProject.API.Services;

public interface IOcrService
{
    string ExtractText(string imagePath);
}
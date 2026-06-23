using Tesseract;

namespace OCRProject.API.Services;

public class OcrService:IOcrService
{
    public string ExtractText(string imagePath)
    {
        using var engine = new TesseractEngine("./tessdata","eng",EngineMode.Default);//Creates OCR engine.

        using var img = Pix.LoadFromFile(imagePath);//Loads image into memory.

        using var page = engine.Process(img);//Runs OCR on image.

        return page.GetText();
    }
}
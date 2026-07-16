namespace ResumeAnalyzer.API.Interfaces;

public interface IPdfService
{
    Task<string> ExtractTextAsync(IFormFile pdfFile);
}
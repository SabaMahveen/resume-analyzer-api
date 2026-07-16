using UglyToad.PdfPig;
using ResumeAnalyzer.API.Interfaces;

namespace ResumeAnalyzer.API.Services;

public class PdfService : IPdfService
{
    public async Task<string> ExtractTextAsync(IFormFile pdfFile)
    {
        if (pdfFile == null || pdfFile.Length == 0)
        {
            throw new ArgumentException("PDF file is empty.");
        }

        using var stream = pdfFile.OpenReadStream();
        using var document = PdfDocument.Open(stream);

        var text = new System.Text.StringBuilder();

        foreach (var page in document.GetPages())
        {
            text.AppendLine(page.Text);
        }

        return await Task.FromResult(text.ToString());
    }
}
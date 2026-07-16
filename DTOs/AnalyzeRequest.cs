using Microsoft.AspNetCore.Http;

namespace ResumeAnalyzer.API.DTOs;

public class AnalyzeRequest
{
    public IFormFile Resume { get; set; } = null!;

    public string JobDescription { get; set; } = string.Empty;
}
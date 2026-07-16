using Microsoft.AspNetCore.Mvc;
using ResumeAnalyzer.API.DTOs;
using ResumeAnalyzer.API.Interfaces;

namespace ResumeAnalyzer.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnalyzeController : ControllerBase
{
    private readonly IPdfService _pdfService;
    private readonly IAIService _aiService;

    public AnalyzeController(
        IPdfService pdfService,
        IAIService aiService)
    {
        _pdfService = pdfService;
        _aiService = aiService;
    }

    [HttpPost]
    public async Task<IActionResult> Analyze([FromForm] AnalyzeRequest request)
    {
        if (request.Resume is null || request.Resume.Length == 0)
        {
            return BadRequest(new { message = "Please upload a non-empty PDF resume." });
        }

        if (string.IsNullOrWhiteSpace(request.JobDescription))
        {
            return BadRequest(new { message = "Please enter a job description." });
        }

        try
        {
            var resumeText = await _pdfService.ExtractTextAsync(request.Resume);

            var result = await _aiService.AnalyzeResumeAsync(
                resumeText,
                request.JobDescription);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new
            {
                message = "The AI analysis service could not process this request. Please try again."
            });
        }
    }
}

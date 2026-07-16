using ResumeAnalyzer.API.DTOs;

namespace ResumeAnalyzer.API.Interfaces;

public interface IAIService
{
    Task<AnalyzeResponse> AnalyzeResumeAsync(
        string resumeText,
        string jobDescription);
}
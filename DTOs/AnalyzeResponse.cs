namespace ResumeAnalyzer.API.DTOs;

public class AnalyzeResponse
{
    public List<string> MatchedSkills { get; set; } = new();

    public List<string> MissingSkills { get; set; } = new();

    public double MatchPercentage { get; set; }

    public string Verdict { get; set; } = string.Empty;

    public List<string> Reasons { get; set; } = new();
}
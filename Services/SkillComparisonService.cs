using ResumeAnalyzer.API.DTOs;
using ResumeAnalyzer.API.Interfaces;

namespace ResumeAnalyzer.API.Services;

public class SkillComparisonService : ISkillComparisonService
{
    public AnalyzeResponse CompareSkills(
        List<string> resumeSkills,
        List<string> jdSkills)
    {
        var matched = jdSkills
            .Where(skill => resumeSkills.Any(r =>
                r.Equals(skill, StringComparison.OrdinalIgnoreCase)))
            .Distinct()
            .ToList();

        var missing = jdSkills
            .Where(skill => !resumeSkills.Any(r =>
                r.Equals(skill, StringComparison.OrdinalIgnoreCase)))
            .Distinct()
            .ToList();

        double percentage = 0;

        if (jdSkills.Count > 0)
        {
            percentage = Math.Round(
                (double)matched.Count / jdSkills.Count * 100,
                2);
        }

        return new AnalyzeResponse
        {
            MatchedSkills = matched,
            MissingSkills = missing,
            MatchPercentage = percentage
        };
    }
}
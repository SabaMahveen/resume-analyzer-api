using ResumeAnalyzer.API.DTOs;

namespace ResumeAnalyzer.API.Interfaces;

public interface ISkillComparisonService
{
    AnalyzeResponse CompareSkills(
        List<string> resumeSkills,
        List<string> jdSkills);
}
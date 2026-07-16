using ResumeAnalyzer.API.DTOs;
using ResumeAnalyzer.API.Interfaces;
using ResumeAnalyzer.API.Models;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ResumeAnalyzer.API.Services;

public class AIService : IAIService
{
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;

    public AIService(
        IConfiguration configuration,
        IHttpClientFactory httpClientFactory)
    {
        _configuration = configuration;
        _httpClient = httpClientFactory.CreateClient();
    }

    public async Task<AnalyzeResponse> AnalyzeResumeAsync(
        string resumeText,
        string jobDescription)
    {
        var apiKey = _configuration["OpenRouter:ApiKey"];
        var model = _configuration["OpenRouter:Model"];

        string prompt = $@"
You are an expert Applicant Tracking System (ATS) Resume Analyzer.

Your task is to compare a candidate's resume with a job description.

Instructions:
- Extract ONLY technical skills from both the resume and the job description.
- Consider equivalent skills where appropriate.
  Examples:
  - React = React.js
  - REST API = RESTful API = REST APIs
- Ignore soft skills, education, certifications, and personal information.
- Classify the candidate using ONLY one of these values:
  - Qualified
  - Almost There
  - Not Yet
- Provide EXACTLY three concise reasons.
- Return ONLY valid JSON.
- Do NOT include markdown, explanations, reasoning, comments, or any text outside the JSON.
- Ensure the JSON is valid and parseable.

Return JSON in exactly this format:

{{
    ""matchedSkills"": [],
    ""missingSkills"": [],
    ""verdict"": """",
    ""reasons"": []
}}

Resume:
{resumeText}

Job Description:
{jobDescription}
";

        var requestBody = new
        {
            model = model,
            messages = new[]
    {
        new
        {
            role = "user",
            content = prompt
        }
    },
            temperature = 0.2,
            max_tokens = 500,
            reasoning = new
            {
                enabled = false
            }
        };
        var json = JsonSerializer.Serialize(requestBody);

        var content = new StringContent(
            json,
            Encoding.UTF8,
            "application/json");
        var url = "https://openrouter.ai/api/v1/chat/completions";

        var request = new HttpRequestMessage(HttpMethod.Post, url);

        request.Headers.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

        request.Content = content;

        var response = await _httpClient.SendAsync(request);

        var responseJson = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(responseJson);
        }

        // Temporary: return the raw Gemini response
        var openRouterResponse =
     JsonSerializer.Deserialize<OpenRouterResponse>(responseJson);

        var aiJson =
            openRouterResponse?.Choices.First().Message.Content;

        var result = JsonSerializer.Deserialize<AnalyzeResponse>(
            aiJson!,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (result is null)
        {
            throw new InvalidOperationException("The AI service returned an empty analysis.");
        }

        result.MatchedSkills ??= new List<string>();
        result.MissingSkills ??= new List<string>();

        var totalSkills = result.MatchedSkills.Count + result.MissingSkills.Count;
        result.MatchPercentage = totalSkills == 0
            ? 0
            : Math.Round((double)result.MatchedSkills.Count / totalSkills * 100, 1);

        return result;
    }
}

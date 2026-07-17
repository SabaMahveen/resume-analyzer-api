# AI Resume Analyzer - Backend

An ASP.NET Core Web API that analyzes a candidate's resume against a job description using AI. The API extracts text from PDF resumes, sends the extracted content along with the job description to an AI model, and returns an ATS-style analysis.

## Features

- Upload Resume (PDF)
- Extract text from PDF
- AI-powered resume analysis
- Skill extraction
- Matched Skills
- Missing Skills
- ATS Match Score
- Candidate Verdict
- Resume Improvement Suggestions
- RESTful API
- Swagger API Documentation

---

## Tech Stack

- ASP.NET Core Web API (.NET 8)
- C#
- OpenRouter API
- HTTP Client
- Dependency Injection
- Swagger / OpenAPI

---

## Project Structure

```
ResumeAnalyzer.API
│
├── Controllers/
│   └── AnalyzeController.cs
│
├── DTOs/
│   ├── AnalyzeRequest.cs
│   └── AnalyzeResponse.cs
│
├── Interfaces/
│   ├── IAIService.cs
│   └── IPdfService.cs
│
├── Services/
│   ├── AIService.cs
│   └── PdfService.cs
│
├── Program.cs
├── appsettings.json
└── ResumeAnalyzer.API.csproj
```

---

## API Workflow

1. Accept resume PDF and job description.
2. Extract text from the uploaded PDF.
3. Build an AI prompt.
4. Send the prompt to the AI model through OpenRouter.
5. Parse the AI response.
6. Return:

- ATS Match Score
- Verdict
- Matched Skills
- Missing Skills
- Reasons

---

## API Endpoint

### Analyze Resume

**POST**

```
/api/analyze
```

### Request

Content-Type

```
multipart/form-data
```

Parameters

| Name | Type | Required |
|------|------|----------|
| Resume | PDF File | Yes |
| JobDescription | String | Yes |

---

### Sample Response

```json
{
  "matchedSkills": [
    "React.js",
    "JavaScript",
    "REST APIs"
  ],
  "missingSkills": [
    "Docker",
    "TypeScript"
  ],
  "matchPercentage": 58,
  "verdict": "Almost There",
  "reasons": [
    "Strong React experience.",
    "Missing Docker knowledge.",
    "Needs ASP.NET Core experience."
  ]
}
```

---

## Installation

Clone the repository

```bash
git clone https://github.com/SabaMahveen/resume-analyzer-api
```

Navigate to the project

```bash
cd ResumeAnalyzer.API
```

Restore packages

```bash
dotnet restore
```

Run the API

```bash
dotnet run
```

Swagger will be available at

```
http://localhost:5037/swagger
```

---

## Configuration

Update **appsettings.json**

```json
{
  "OpenRouter": {
    "ApiKey": "YOUR_OPENROUTER_API_KEY",
    "Model": "qwen/qwen3-235b-a22b"
  }
}
```

> **Note:** Never commit your actual API key to GitHub. Replace it with a placeholder before pushing the repository.

---

## Frontend Repository

The React frontend for this project is available here:

```
https://github.com/SabaMahveen/resume-analyzer-ui.git
```

---

## Future Enhancements

- Backend ATS score calculation
- Resume keyword highlighting
- Export PDF report
- Resume history
- Authentication & Authorization
- Resume optimization suggestions
- AI model selection
- Logging & exception handling improvements

---

## Author

**Saba Mahveen**

GitHub:
https://github.com/SabaMahveen

LinkedIn:
https://www.linkedin.com/in/sabamahveen/        
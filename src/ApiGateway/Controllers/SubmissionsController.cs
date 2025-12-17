using ApiGateway.Services;
using ApplicationContracts;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers;

[ApiController]
[Route("api/submissions")]
public class SubmissionsController : ControllerBase
{
    private readonly FileStoringClient _fileStoringClient;
    private readonly FileAnalysisClient _fileAnalysisClient;

    public SubmissionsController(FileStoringClient fileStoringClient, FileAnalysisClient fileAnalysisClient)
    {
        _fileStoringClient = fileStoringClient;
        _fileAnalysisClient = fileAnalysisClient;
    }

    [HttpPost]
    public IActionResult Submit([FromForm] SubmissionRequestDto request, IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("File is required");
        }

        var submissionId = Guid.NewGuid();
        var upload = _fileStoringClient.Upload(submissionId, file);

        var analysisRequest = new AnalyzeSubmissionRequestDto
        {
            SubmissionId = submissionId,
            AssignmentId = request.AssignmentId,
            StudentId = request.StudentId,
            StudentName = request.StudentName,
            FileName = upload.StoredFileName
        };

        _fileAnalysisClient.StartAnalysis(analysisRequest);

        return Accepted(new SubmissionResponseDto
        {
            SubmissionId = submissionId,
            Status = "Processing",
            StoredFileName = upload.StoredFileName
        });
    }

    [HttpGet("{submissionId:guid}/wordcloud")]
    public IActionResult GetWordCloud(Guid submissionId)
    {
        var url = _fileAnalysisClient.GetWordCloudUrl(submissionId);
        if (string.IsNullOrWhiteSpace(url))
        {
            return NotFound();
        }

        return Ok(new { submissionId, wordCloudUrl = url });
    }
}

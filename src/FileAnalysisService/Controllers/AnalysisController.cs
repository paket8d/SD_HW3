using ApplicationContracts;
using FileAnalysisService.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileAnalysisService.Controllers;

[ApiController]
[Route("internal")]
public class AnalysisController : ControllerBase
{
    private readonly IAnalysisService _analysisService;

    public AnalysisController(IAnalysisService analysisService)
    {
        _analysisService = analysisService;
    }

    [HttpPost("analyze")]
    public IActionResult Analyze([FromBody] AnalyzeSubmissionRequestDto request)
    {
        _analysisService.Process(request);
        return Accepted();
    }

    [HttpGet("reports/{submissionId:guid}")]
    public IActionResult GetReport(Guid submissionId)
    {
        var report = _analysisService.GetReport(submissionId);
        return report is null ? NotFound() : Ok(report);
    }

    [HttpGet("reports/{submissionId:guid}/wordcloud")]
    public IActionResult GetWordCloud(Guid submissionId)
    {
        var url = _analysisService.GetWordCloudUrl(submissionId);
        return url is null ? NotFound() : Ok(new { submissionId, wordCloudUrl = url });
    }
}

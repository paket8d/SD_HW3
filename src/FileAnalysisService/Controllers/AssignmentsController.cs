using ApplicationContracts;
using FileAnalysisService.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileAnalysisService.Controllers;

[ApiController]
[Route("internal/assignments")]
public class AssignmentsController : ControllerBase
{
    private readonly IAnalysisService _analysisService;

    public AssignmentsController(IAnalysisService analysisService)
    {
        _analysisService = analysisService;
    }

    [HttpGet("{assignmentId:guid}/reports")]
    public IActionResult GetReports(Guid assignmentId)
    {
        var reports = _analysisService.GetReportsByAssignment(assignmentId);
        if (reports.Count == 0)
        {
            return NotFound();
        }

        return Ok(reports);
    }
}


using ApiGateway.Services;
using ApplicationContracts;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers;

[ApiController]
[Route("api/assignments")]
public class AssignmentsController : ControllerBase
{
    private readonly FileAnalysisClient _analysisClient;

    public AssignmentsController(FileAnalysisClient analysisClient)
    {
        _analysisClient = analysisClient;
    }

    [HttpGet("{assignmentId:guid}/reports")]
    public IActionResult GetReports(Guid assignmentId)
    {
        var reports = _analysisClient.GetReportsByAssignment(assignmentId);
        if (reports.Count == 0)
        {
            return NotFound();
        }

        return Ok(reports);
    }
}

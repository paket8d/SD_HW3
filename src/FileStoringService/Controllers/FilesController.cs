using ApplicationContracts;
using FileStoringService.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileStoringService.Controllers;

[ApiController]
[Route("internal/files")]
public class FilesController : ControllerBase
{
    private readonly IFileStorageService _storageService;

    public FilesController(IFileStorageService storageService)
    {
        _storageService = storageService;
    }

    [HttpPost]
    public IActionResult Upload([FromForm] Guid submissionId, IFormFile file)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest("File is required");
        }

        var storedFileName = _storageService.Save(submissionId, file);
        return Ok(new FileUploadResponseDto { SubmissionId = submissionId, StoredFileName = storedFileName });
    }

    [HttpGet("{submissionId:guid}/{fileName}")]
    public IActionResult Download(Guid submissionId, string fileName)
    {
        var streamResult = _storageService.Download(submissionId, fileName);
        return streamResult;
    }
}

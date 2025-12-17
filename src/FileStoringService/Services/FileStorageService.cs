using System.Text;
using FileStoringService.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FileStoringService.Services;

public interface IFileStorageService
{
    string Save(Guid submissionId, IFormFile file);
    FileStreamResult Download(Guid submissionId, string fileName);
}

public class FileStorageService : IFileStorageService
{
    private readonly FileStorageOptions _options;
    private readonly ILogger<FileStorageService> _logger;

    public FileStorageService(IOptions<FileStorageOptions> options, ILogger<FileStorageService> logger)
    {
        _options = options.Value;
        _logger = logger;
        Directory.CreateDirectory(_options.BasePath);
    }

    public string Save(Guid submissionId, IFormFile file)
    {
        var submissionFolder = Path.Combine(_options.BasePath, submissionId.ToString());
        Directory.CreateDirectory(submissionFolder);

        var sanitizedName = SanitizeName(file.FileName);
        var storedFileName = $"{submissionId:N}_{sanitizedName}";
        var destinationPath = Path.Combine(submissionFolder, storedFileName);

        using var destination = File.Create(destinationPath);
        using var source = file.OpenReadStream();
        source.CopyTo(destination);

        _logger.LogInformation("Stored file {File} for submission {SubmissionId}", storedFileName, submissionId);
        return storedFileName;
    }

    public FileStreamResult Download(Guid submissionId, string fileName)
    {
        var submissionFolder = Path.Combine(_options.BasePath, submissionId.ToString());
        var filePath = Path.Combine(submissionFolder, fileName);

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"File {fileName} for submission {submissionId} not found", filePath);
        }

        var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        return new FileStreamResult(stream, "application/octet-stream")
        {
            FileDownloadName = fileName
        };
    }

    private static string SanitizeName(string original)
    {
        if (string.IsNullOrWhiteSpace(original))
        {
            return "submission";
        }

        var cleaned = Path.GetFileName(original);
        var builder = new StringBuilder(cleaned.Length);
        foreach (var ch in cleaned)
        {
            if (char.IsLetterOrDigit(ch) || ch is '.' or '-')
            {
                builder.Append(ch);
            }
            else if (char.IsWhiteSpace(ch) || ch == '_')
            {
                builder.Append('-');
            }
        }

        var result = builder.ToString().Trim('-');
        return string.IsNullOrEmpty(result) ? "submission" : result;
    }
}

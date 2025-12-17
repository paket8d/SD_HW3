using ApplicationContracts;
using FileAnalysisService.Persistence;
using FileAnalysisService.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace FileAnalysisService.Services;

public interface IAnalysisService
{
    void Process(AnalyzeSubmissionRequestDto request);
    SubmissionReportDto? GetReport(Guid submissionId);
    string? GetWordCloudUrl(Guid submissionId);
    IReadOnlyCollection<SubmissionReportDto> GetReportsByAssignment(Guid assignmentId);
}

public class AnalysisService : IAnalysisService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IPlagiarismAnalyzer _plagiarismAnalyzer;
    private readonly IWordCloudClient _wordCloudClient;
    private readonly ISubmissionFileClient _fileClient;
    private readonly ILogger<AnalysisService> _logger;

    public AnalysisService(
        ApplicationDbContext dbContext,
        IPlagiarismAnalyzer plagiarismAnalyzer,
        IWordCloudClient wordCloudClient,
        ISubmissionFileClient fileClient,
        ILogger<AnalysisService> logger)
    {
        _dbContext = dbContext;
        _plagiarismAnalyzer = plagiarismAnalyzer;
        _wordCloudClient = wordCloudClient;
        _fileClient = fileClient;
        _logger = logger;
    }

    public void Process(AnalyzeSubmissionRequestDto request)
    {
        var submission = EnsureSubmission(request);
        var text = _fileClient.Download(submission.Id, request.FileName);
        text = text.Replace("\0", string.Empty);
        var normalized = NormalizeText(text);
        var result = _plagiarismAnalyzer.Analyze(request.AssignmentId, normalized);
        submission.FileHash = result.hash;

        var wordCloudUrl = _wordCloudClient.Generate(text);

        var report = new Report
        {
            Id = Guid.NewGuid(),
            SubmissionId = submission.Id,
            IsPlagiarism = result.isPlagiarism,
            SimilarityScore = result.score,
            WordCloudUrl = wordCloudUrl,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _dbContext.Reports.Add(report);
        _dbContext.SaveChanges();
        _logger.LogInformation("Report {ReportId} saved for submission {SubmissionId}", report.Id, submission.Id);
    }

    public SubmissionReportDto? GetReport(Guid submissionId)
    {
        var report = _dbContext.Reports
            .AsNoTracking()
            .Include(r => r.Submission)
            .ThenInclude(s => s.Student)
            .Include(r => r.Submission.Assignment)
            .FirstOrDefault(r => r.SubmissionId == submissionId);

        if (report is null)
        {
            return null;
        }

        return new SubmissionReportDto
        {
            SubmissionId = report.SubmissionId,
            AssignmentId = report.Submission.AssignmentId,
            StudentId = report.Submission.StudentId,
            StudentName = report.Submission.Student.FullName,
            Status = ReportStatus.Completed,
            IsPlagiarism = report.IsPlagiarism,
            SimilarityScore = report.SimilarityScore,
            WordCloudUrl = report.WordCloudUrl,
            CreatedAt = report.CreatedAt,
            StoredFileName = report.Submission.FileName
        };
    }

    public string? GetWordCloudUrl(Guid submissionId)
    {
        return _dbContext.Reports
            .Where(r => r.SubmissionId == submissionId)
            .Select(r => r.WordCloudUrl)
            .FirstOrDefault();
    }

    public IReadOnlyCollection<SubmissionReportDto> GetReportsByAssignment(Guid assignmentId)
    {
        var reports = _dbContext.Reports
            .AsNoTracking()
            .Include(r => r.Submission)
            .ThenInclude(s => s.Student)
            .Include(r => r.Submission.Assignment)
            .Where(r => r.Submission.AssignmentId == assignmentId)
            .OrderByDescending(r => r.CreatedAt)
            .ToList();

        return reports.Select(r => new SubmissionReportDto
        {
            SubmissionId = r.SubmissionId,
            AssignmentId = r.Submission.AssignmentId,
            StudentId = r.Submission.StudentId,
            StudentName = r.Submission.Student.FullName,
            Status = ReportStatus.Completed,
            IsPlagiarism = r.IsPlagiarism,
            SimilarityScore = r.SimilarityScore,
            WordCloudUrl = r.WordCloudUrl,
            CreatedAt = r.CreatedAt,
            StoredFileName = r.Submission.FileName
        }).ToList();
    }

    private Submission EnsureSubmission(AnalyzeSubmissionRequestDto request)
    {
        var submission = _dbContext.Submissions
            .Include(s => s.Student)
            .Include(s => s.Assignment)
            .FirstOrDefault(s => s.Id == request.SubmissionId);

        if (submission is not null)
        {
            return submission;
        }

        var student = _dbContext.Students.Find(request.StudentId)
                      ?? new Student { Id = request.StudentId, FullName = request.StudentName };
        var assignment = _dbContext.Assignments.Find(request.AssignmentId)
                        ?? new Assignment { Id = request.AssignmentId, Title = $"Assignment {request.AssignmentId}" };

        submission = new Submission
        {
            Id = request.SubmissionId,
            StudentId = request.StudentId,
            Student = student,
            AssignmentId = request.AssignmentId,
            Assignment = assignment,
            FileName = request.FileName,
            SubmittedAt = DateTimeOffset.UtcNow
        };

        _dbContext.Submissions.Add(submission);
        _dbContext.SaveChanges();
        return submission;
    }

    private static string NormalizeText(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        var cleaned = text.Replace("\0", string.Empty);
        var normalized = new string(cleaned
            .ToLowerInvariant()
            .Where(char.IsLetterOrDigit)
            .ToArray());
        return normalized;
    }
}

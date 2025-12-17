using FileAnalysisService.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace FileAnalysisService.Services;

public interface IPlagiarismAnalyzer
{
    (bool isPlagiarism, double score, string hash) Analyze(Guid assignmentId, string normalizedText);
}

public class PlagiarismAnalyzer : IPlagiarismAnalyzer
{
    private readonly ApplicationDbContext _dbContext;

    public PlagiarismAnalyzer(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public (bool isPlagiarism, double score, string hash) Analyze(Guid assignmentId, string normalizedText)
    {
        var hash = ComputeHash(normalizedText);
        var existingSubmission = _dbContext.Submissions
            .AsNoTracking()
            .Where(s => s.AssignmentId == assignmentId && s.FileHash == hash)
            .OrderBy(s => s.SubmittedAt)
            .FirstOrDefault();

        var isPlagiarism = existingSubmission is not null;
        var score = isPlagiarism ? 1d : 0d;
        return (isPlagiarism, score, hash);
    }

    private static string ComputeHash(string text)
    {
        using var sha = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(text);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
}

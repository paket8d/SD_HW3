namespace FileAnalysisService.Persistence.Entities;

public sealed class Report
{
    public Guid Id { get; set; }
    public Guid SubmissionId { get; set; }
    public Submission Submission { get; set; } = null!;
    public bool IsPlagiarism { get; set; }
    public double SimilarityScore { get; set; }
    public string WordCloudUrl { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}


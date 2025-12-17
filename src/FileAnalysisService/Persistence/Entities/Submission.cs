namespace FileAnalysisService.Persistence.Entities;

public sealed class Submission
{
    public Guid Id { get; set; }
    public Guid AssignmentId { get; set; }
    public Assignment Assignment { get; set; } = null!;
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public string FileName { get; set; } = string.Empty;
    public string FileHash { get; set; } = string.Empty;
    public DateTimeOffset SubmittedAt { get; set; }
    public ICollection<Report> Reports { get; set; } = new List<Report>();
}


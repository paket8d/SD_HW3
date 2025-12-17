namespace FileAnalysisService.Persistence.Entities;

public sealed class Assignment
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ICollection<Submission> Submissions { get; set; } = new List<Submission>();
}


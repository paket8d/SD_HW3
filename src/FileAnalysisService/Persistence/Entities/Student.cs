namespace FileAnalysisService.Persistence.Entities;

public sealed class Student
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public ICollection<Submission> Submissions { get; set; } = new List<Submission>();
}


﻿namespace ApplicationContracts;

public class SubmissionRequestDto
{
    public Guid AssignmentId { get; set; }
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
}

public class SubmissionResponseDto
{
    public Guid SubmissionId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StoredFileName { get; set; } = string.Empty;
}

public class FileUploadResponseDto
{
    public Guid SubmissionId { get; set; }
    public string StoredFileName { get; set; } = string.Empty;
}

public class AnalyzeSubmissionRequestDto
{
    public Guid SubmissionId { get; set; }
    public Guid AssignmentId { get; set; }
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
}

public class SubmissionReportDto
{
    public Guid SubmissionId { get; set; }
    public Guid AssignmentId { get; set; }
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public ReportStatus Status { get; set; }
    public bool IsPlagiarism { get; set; }
    public double SimilarityScore { get; set; }
    public string WordCloudUrl { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public string StoredFileName { get; set; } = string.Empty;
}

public enum ReportStatus
{
    Pending = 0,
    Completed = 1,
    Failed = 2
}

namespace FileStoringService.Options;

public sealed class FileStorageOptions
{
    public const string SectionName = "Storage";
    public string BasePath { get; set; } = Path.Combine(AppContext.BaseDirectory, "files");
}


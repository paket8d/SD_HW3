using System.Net.Http.Headers;
using System.Text;

namespace FileAnalysisService.Services;

public interface ISubmissionFileClient
{
    string Download(Guid submissionId, string storedFileName);
}

public class SubmissionFileClient : ISubmissionFileClient
{
    private readonly HttpClient _httpClient;

    public SubmissionFileClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public string Download(Guid submissionId, string storedFileName)
    {
        var requestUri = $"internal/files/{submissionId}/{storedFileName}";
        var response = _httpClient.GetAsync(requestUri).GetAwaiter().GetResult();
        response.EnsureSuccessStatusCode();

        var data = response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();
        return Encoding.UTF8.GetString(data);
    }
}

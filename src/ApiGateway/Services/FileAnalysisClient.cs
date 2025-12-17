using System.Net;
using System.Net.Http.Json;
using ApplicationContracts;

namespace ApiGateway.Services;

public class FileAnalysisClient
{
    private const string AnalyzeEndpoint = "internal/analyze";
    private const string ReportsEndpoint = "internal/reports";
    private readonly HttpClient _httpClient;

    public FileAnalysisClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public void StartAnalysis(AnalyzeSubmissionRequestDto request)
    {
        var response = _httpClient.PostAsJsonAsync(AnalyzeEndpoint, request).GetAwaiter().GetResult();
        response.EnsureSuccessStatusCode();
    }

    public SubmissionReportDto? GetReport(Guid submissionId)
    {
        return _httpClient.GetFromJsonAsync<SubmissionReportDto?>($"{ReportsEndpoint}/{submissionId}").GetAwaiter().GetResult();
    }

    public string? GetWordCloudUrl(Guid submissionId)
    {
        var response = _httpClient.GetAsync($"{ReportsEndpoint}/{submissionId}/wordcloud").GetAwaiter().GetResult();
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var content = response.Content.ReadFromJsonAsync<Dictionary<string, string>>().GetAwaiter().GetResult();
        if (content is null || !content.TryGetValue("wordCloudUrl", out var url))
        {
            return null;
        }

        return url;
    }

    public IReadOnlyCollection<SubmissionReportDto> GetReportsByAssignment(Guid assignmentId)
    {
        var response = _httpClient.GetAsync($"internal/assignments/{assignmentId}/reports").GetAwaiter().GetResult();
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return Array.Empty<SubmissionReportDto>();
        }
        response.EnsureSuccessStatusCode();
        return response.Content.ReadFromJsonAsync<IReadOnlyCollection<SubmissionReportDto>>().GetAwaiter().GetResult()
               ?? Array.Empty<SubmissionReportDto>();
    }
}

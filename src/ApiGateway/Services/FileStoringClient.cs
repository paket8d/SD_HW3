using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Mime;
using System.Text;
using ApplicationContracts;
using Microsoft.AspNetCore.Http;

namespace ApiGateway.Services;

public class FileStoringClient
{
    private const string UploadEndpoint = "internal/files";
    private readonly HttpClient _httpClient;

    public FileStoringClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public FileUploadResponseDto Upload(Guid submissionId, IFormFile file)
    {
        using var content = new MultipartFormDataContent();
        using var fileStream = file.OpenReadStream();
        var streamContent = new StreamContent(fileStream);
        streamContent.Headers.ContentType = MediaTypeHeaderValue.Parse(file.ContentType ?? MediaTypeNames.Application.Octet);
        content.Add(streamContent, "file", file.FileName);
        content.Add(new StringContent(submissionId.ToString("N"), Encoding.UTF8, MediaTypeNames.Text.Plain), "submissionId");

        var response = _httpClient.PostAsync(UploadEndpoint, content).GetAwaiter().GetResult();
        response.EnsureSuccessStatusCode();

        var payload = response.Content.ReadFromJsonAsync<FileUploadResponseDto>().GetAwaiter().GetResult();
        return payload ?? throw new InvalidOperationException("File storing service returned empty payload");
    }
}

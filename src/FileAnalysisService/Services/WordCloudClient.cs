using System.Net.Http.Json;
using Microsoft.Extensions.Logging;

namespace FileAnalysisService.Services;

public interface IWordCloudClient
{
    string Generate(string text);
}

public class WordCloudClient : IWordCloudClient
{
    private readonly Uri _baseUri;

    public WordCloudClient(HttpClient httpClient)
    {
        _baseUri = httpClient.BaseAddress ?? new Uri("https://quickchart.io/");
    }

    public string Generate(string text)
    {
        var safeText = (text ?? string.Empty).Replace("\0", string.Empty);
        if (safeText.Length > 1200)
        {
            safeText = safeText[..1200];
        }

        var encoded = Uri.EscapeDataString(safeText);
        var relative = $"wordcloud?width=600&height=400&format=png&text={encoded}";
        return new Uri(_baseUri, relative).ToString();
    }
}

using System.Text;
using System.Text.Json;
using BookTracker.Application.DTOs;
using BookTracker.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace BookTracker.Infrastructure.AI;

public class GeminiAiService : IAIService
{
    private const int SummaryPointCount = 3;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly GeminiOptions _options;
    private readonly ILogger<GeminiAiService> _logger;

    public GeminiAiService(
        HttpClient httpClient,
        GeminiOptions options,
        ILogger<GeminiAiService> logger)
    {
        _httpClient = httpClient;
        _options = options;
        _logger = logger;
    }

    public async Task<BookSummaryResponse> SummarizeBookAsync(
        BookResponse book,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new InvalidOperationException(
                "AI:ApiKey tanımlı değil. Geliştirme ortamında 'dotnet user-secrets set \"AI:ApiKey\" \"...\"' komutunu çalıştırın.");
        }

        var endpoint = $"{_options.BaseUrl.TrimEnd('/')}/models/{_options.Model}:generateContent";

        var descriptionText = string.IsNullOrWhiteSpace(book.Description)
            ? "Açıklama girilmemiş; yalnızca kitabın bilinen genel temasından spoiler vermeden özet çıkar."
            : book.Description;

        var requestBody = new
        {
            systemInstruction = new
            {
                parts = new[]
                {
                    new
                    {
                        text = $"Sen bir kitap asistanısın. Verilen kitap için Türkçe, spoiler içermeyen, net ve kısa tam {SummaryPointCount} maddelik özet oluştur."
                    }
                }
            },
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new
                        {
                            text = $"Kitap: {book.Title}\nYazar: {book.Author}\nTür: {book.Genre}\nSayfa: {book.PageCount}\nAçıklama: {descriptionText}"
                        }
                    }
                }
            },
            generationConfig = new
            {
                responseMimeType = "application/json",
                responseJsonSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        keyPoints = new
                        {
                            type = "array",
                            items = new { type = "string" }
                        }
                    },
                    required = new[] { "keyPoints" }
                }
            }
        };

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, endpoint)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json")
        };
        httpRequest.Headers.Add("x-goog-api-key", _options.ApiKey);

        using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
        var rawResponse = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Gemini API hatası: {StatusCode} - {Body}", response.StatusCode, rawResponse);
            throw new HttpRequestException($"Gemini API yanıtı başarısız: {(int)response.StatusCode}");
        }

        var summaryText = ExtractCandidateText(rawResponse);
        var payload = JsonSerializer.Deserialize<SummaryPayload>(summaryText, JsonOptions);

        if (payload?.KeyPoints is null || payload.KeyPoints.Count == 0)
        {
            throw new HttpRequestException("Gemini API geçerli bir özet listesi döndürmedi.");
        }

        return new BookSummaryResponse(book.Id, book.Title, payload.KeyPoints);
    }

    private static string ExtractCandidateText(string rawResponse)
    {
        using var document = JsonDocument.Parse(rawResponse);
        if (!document.RootElement.TryGetProperty("candidates", out var candidates) ||
            candidates.GetArrayLength() == 0)
        {
            throw new HttpRequestException("Gemini API aday yanıt üretmedi.");
        }

        var firstCandidate = candidates[0];
        if (!firstCandidate.TryGetProperty("content", out var content) ||
            !content.TryGetProperty("parts", out var parts) ||
            parts.GetArrayLength() == 0 ||
            !parts[0].TryGetProperty("text", out var textElement))
        {
            throw new HttpRequestException("Gemini API metin içeriği döndürmedi.");
        }

        return textElement.GetString() ?? string.Empty;
    }

    private sealed record SummaryPayload(List<string>? KeyPoints);
}

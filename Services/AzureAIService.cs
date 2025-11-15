using System.Text;
using System.Text.Json;
using VaderSharp2;

namespace Fall2025_Project3_dmmather.Services;

public class AzureAIService
{
    private readonly HttpClient _httpClient;
    private readonly string _endpoint;
    private readonly string _apiKey;
    private readonly string _deploymentName;

    public AzureAIService(IConfiguration configuration, IHttpClientFactory httpClientFactory)
    {
        _endpoint = configuration["AzureAI:Endpoint"] 
            ?? throw new InvalidOperationException("AzureAI:Endpoint not configured");
        _apiKey = configuration["AzureAI:ApiKey"] 
            ?? throw new InvalidOperationException("AzureAI:ApiKey not configured");
        _deploymentName = configuration["AzureAI:DeploymentName"] ?? "gpt-4.1-nano";
        
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.BaseAddress = new Uri(_endpoint);
        _httpClient.DefaultRequestHeaders.Add("api-key", _apiKey);
    }

    public async Task<List<string>> GenerateMovieReviewsAsync(string movieTitle, string genre, int year)
    {
        var prompt = $"Generate exactly 3 short movie reviews (each 1-2 sentences) for the movie '{movieTitle}' ({genre}, {year}). " +
                     "Make the reviews diverse in opinion - some positive, some negative, some neutral. " +
                     "Return ONLY the reviews, one per line, with no numbering, no titles, no additional text. " +
                     "Each review should be on its own line.";

        var requestBody = new
        {
            messages = new[]
            {
                new { role = "user", content = prompt }
            },
            max_tokens = 1000,
            temperature = 0.7
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(
            $"openai/deployments/{_deploymentName}/chat/completions?api-version=2024-02-15-preview",
            content);

        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync();
        var responseObj = JsonSerializer.Deserialize<JsonElement>(responseJson);
        
        var responseContent = responseObj.GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? string.Empty;

        var reviews = responseContent.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Select(r => r.Trim())
            .Take(3)
            .ToList();

        return reviews;
    }

    public async Task<List<string>> GenerateActorTweetsAsync(string actorName, string gender, int age)
    {
        var prompt = $"Generate exactly 5 short tweets (each 1-2 sentences, max 280 characters each) about the actor '{actorName}' ({gender}, age {age}). " +
                     "Make the tweets diverse in opinion - some positive, some negative, some neutral. " +
                     "Return ONLY the tweets, one per line, with no numbering, no hashtags, no @ mentions, no additional text. " +
                     "Each tweet should be on its own line.";

        var requestBody = new
        {
            messages = new[]
            {
                new { role = "user", content = prompt }
            },
            max_tokens = 2000,
            temperature = 0.7
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(
            $"openai/deployments/{_deploymentName}/chat/completions?api-version=2024-02-15-preview",
            content);

        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync();
        var responseObj = JsonSerializer.Deserialize<JsonElement>(responseJson);
        
        var responseContent = responseObj.GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? string.Empty;

        var tweets = responseContent.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => t.Trim())
            .Take(5)
            .ToList();

        return tweets;
    }

    public SentimentAnalysisResult AnalyzeSentiment(string text)
    {
        var analyzer = new SentimentIntensityAnalyzer();
        var results = analyzer.PolarityScores(text);
        
        return new SentimentAnalysisResult
        {
            Compound = results.Compound,
            Positive = results.Positive,
            Negative = results.Negative,
            Neutral = results.Neutral
        };
    }

    public string GetOverallSentiment(double compound)
    {
        if (compound >= 0.05)
            return "Positive";
        else if (compound <= -0.05)
            return "Negative";
        else
            return "Neutral";
    }
}

public class SentimentAnalysisResult
{
    public double Compound { get; set; }
    public double Positive { get; set; }
    public double Negative { get; set; }
    public double Neutral { get; set; }
}

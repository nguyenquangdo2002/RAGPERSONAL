using System.Text;
using Newtonsoft.Json;

namespace RAGPERSONER.Services;

public class OllamaEmbeddingService
{
    private readonly HttpClient _httpClient;

    public OllamaEmbeddingService()
    {
        _httpClient = new HttpClient();
    }

    public async Task<List<float>> GenerateEmbedding(
        string text)
    {
        var request = new
        {
            model = "nomic-embed-text",
            prompt = text
        };

        var json =
            JsonConvert.SerializeObject(request);

        var content =
            new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

        var response =
            await _httpClient.PostAsync(
                "http://localhost:11434/api/embeddings",
                content);

        response.EnsureSuccessStatusCode();

        var responseString =
            await response.Content.ReadAsStringAsync();

        dynamic result =
            JsonConvert.DeserializeObject(responseString)!;

        var embedding =
            ((Newtonsoft.Json.Linq.JArray)
             result.embedding)
            .Select(x => (float)x)
            .ToList();

        return embedding;
    }
}
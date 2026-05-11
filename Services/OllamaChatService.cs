using System.Text;
using Newtonsoft.Json;

namespace RAGPERSONER.Services;

public class OllamaChatService
{
    private readonly HttpClient _httpClient;

    public OllamaChatService()
    {
        _httpClient = new HttpClient();
    }

    public async Task<string> Ask(
        string prompt)
    {
        var request = new
        {
            model = "llama3",
            prompt = prompt,
            stream = false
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
                "http://localhost:11434/api/generate",
                content);

        response.EnsureSuccessStatusCode();

        var responseString =
            await response.Content
                .ReadAsStringAsync();

        dynamic result =
            JsonConvert
                .DeserializeObject(responseString)!;

        return result.response.ToString();
    }
}
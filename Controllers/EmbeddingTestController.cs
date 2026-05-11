using Microsoft.AspNetCore.Mvc;
using RAGPERSONER.Services;

namespace RAGPERSONER.Controllers;

[ApiController]
[Route("api/embed")]
public class EmbeddingTestController : ControllerBase
{
    private readonly OllamaEmbeddingService _embeddingService;

    public EmbeddingTestController(
        OllamaEmbeddingService embeddingService)
    {
        _embeddingService = embeddingService;
    }

    [HttpGet]
    public async Task<IActionResult> Test()
    {
        var embedding =
            await _embeddingService.GenerateEmbedding(
                "protein for muscle growth");

        return Ok(new
        {
            Dimensions = embedding.Count,
            First10 = embedding.Take(10)
        });
    }
}
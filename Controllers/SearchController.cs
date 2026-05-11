using Microsoft.AspNetCore.Mvc;
using RAGPERSONER.Services;

namespace RAGPERSONER.Controllers;

[ApiController]
[Route("api/search")]
public class SearchController : ControllerBase
{
    private readonly OllamaEmbeddingService _embeddingService;
    private readonly VectorRepository _repository;

    public SearchController(
        OllamaEmbeddingService embeddingService,
        VectorRepository repository)
    {
        _embeddingService = embeddingService;
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string query,
        [FromQuery] string category)
    {
        var embedding =
            await _embeddingService
                .GenerateEmbedding(query);

        var results =
            await _repository.SearchSimilar(
                embedding, 5);

        return Ok(new
        {
            Query = query,
            Results = results
        });
    }
}
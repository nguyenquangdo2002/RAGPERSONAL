using Microsoft.AspNetCore.Mvc;
using RAGPERSONER.Services;
using UglyToad.PdfPig;

namespace RAGPERSONER.Controllers;

[ApiController]
[Route("api/upload")]
public class UploadController : ControllerBase
{
    private readonly TextChunkService _chunkService;
    private readonly OllamaEmbeddingService _embeddingService;
    private readonly VectorRepository _repository;

    public UploadController(
        TextChunkService chunkService,
        OllamaEmbeddingService embeddingService,
        VectorRepository repository)
    {
        _chunkService = chunkService;
        _embeddingService = embeddingService;
        _repository = repository;
    }

    
    [HttpPost]
    public async Task<IActionResult>
    UploadPdf(
        IFormFile file,
        [FromQuery] string category)
    {
        if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded");
            }

            if (!file.FileName.EndsWith(".pdf"))
            {
                return BadRequest("Only PDF files allowed");
            }

        var uploadsFolder =
            Path.Combine(
                Directory.GetCurrentDirectory(),
                "Uploads");

        Directory.CreateDirectory(uploadsFolder);

        var filePath =
            Path.Combine(
                uploadsFolder,
                file.FileName);

        await using (var stream =
                     new FileStream(
                         filePath,
                         FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        string text = "";

        try
            {
                using (var document =
                    PdfDocument.Open(filePath))
                {
                    foreach (var page in document.GetPages())
                    {
                        text += page.Text + "\n";
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Error = "Invalid PDF",
                    Message = ex.Message
                });
            }

        var chunks = _chunkService.Chunk(text);

        foreach (var chunk in chunks)
        {
            var embedding =
                await _embeddingService
                    .GenerateEmbedding(chunk);

            await _repository.SaveChunk(
                chunk,
                embedding,
                category);
        }

        return Ok(new
        {
            File = file.FileName,
            Length = text.Length,
            ChunkCount = chunks.Count,
            SavedToVectorDb = true
        });
    }
}
using Microsoft.AspNetCore.Mvc;
using RAGPERSONER.Services;
using System.Text;

namespace RAGPERSONER.Controllers;

[ApiController]
[Route("api/rag")]
public class RagController : ControllerBase
{
    private readonly OllamaEmbeddingService _embeddingService;
    private readonly VectorRepository _repository;
    private readonly OllamaChatService _chatService;

    public RagController(
        OllamaEmbeddingService embeddingService,
        VectorRepository repository,
        OllamaChatService chatService)
    {
        _embeddingService = embeddingService;
        _repository = repository;
        _chatService = chatService;
    }

    [HttpGet]
    public async Task<IActionResult> Ask(
        [FromQuery] string question)
    {
        // 1. Generate embedding
        var embedding =
            await _embeddingService
                .GenerateEmbedding(question);

        // 2. Global semantic search
        var chunks =
            await _repository
                .HybridSearch(question, embedding, 5);

        var hasRelevantKnowledge =
            chunks.Any();
        // 3. Build context
        var contextBuilder =
            new StringBuilder();

        foreach (var chunk in chunks)
        {
            contextBuilder.AppendLine(
                $"CATEGORY: {chunk.Category}");

            contextBuilder.AppendLine(
                chunk.Content);

            contextBuilder.AppendLine("\n---\n");
        }

        // 4. Prompt
        // var prompt =
        //     $"""
        //     You are a helpful AI assistant.

        //     Answer ONLY using the provided context.

        //     If the context is not relevant,
        //     say:
        //     "I don't have enough information."

        //     Context:
        //     {contextBuilder}

        //     User Question:
        //     {question}

        //     Answer:
        //     """;
        string prompt;

        if (hasRelevantKnowledge)
        {
            prompt =
                $"""
                Bạn là AI assistant.

                QUY TẮC:
                - Luôn trả lời bằng NGÔN NGỮ của user.
                - Nếu user hỏi tiếng Việt -> trả lời tiếng Việt.
                - Trả lời ngắn gọn, tự nhiên.
                - Ưu tiên dùng context được cung cấp.
                - Nếu context chưa đủ,
                có thể dùng thêm kiến thức chung.

                CONTEXT:
                {contextBuilder}

                USER QUESTION:
                {question}

                ANSWER:
                """;
        }
        else
        {
            prompt =
                $"""
                Bạn là AI assistant.

                QUY TẮC:
                - Luôn trả lời bằng NGÔN NGỮ của user.
                - Nếu user hỏi tiếng Việt -> trả lời tiếng Việt.
                - Knowledge base chưa có đủ dữ liệu liên quan.
                - Vẫn hỗ trợ user bằng kiến thức chung.
                - Trả lời tự nhiên, ngắn gọn.

                USER QUESTION:
                {question}

                ANSWER:
                """;
        }
        // 5. Generate answer
        var answer =
            await _chatService.Ask(prompt);

        // 6. Return response
       return Ok(new
            {
                Question = question,
                UsedKnowledgeBase = hasRelevantKnowledge,
                SourceCount = chunks.Count,
                Answer = answer,
                Sources = chunks.Select(x => new
                {
                    x.Category,
                    x.Distance
                })
            });
    }
}
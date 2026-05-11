using Dapper;
using Npgsql;
using RAGPERSONER.Models;
namespace RAGPERSONER.Services;

public class VectorRepository
{
    private readonly IConfiguration _config;

    public VectorRepository(
        IConfiguration config)
    {
        _config = config;
    }

    // public async Task SaveChunk(
    //     string content,
    //     List<float> embedding)
    // {
    //     var connString =
    //         _config.GetConnectionString(
    //             "DefaultConnection");

    //     await using var conn =
    //         new NpgsqlConnection(connString);

    //     await conn.OpenAsync();

    //     var vectorString =
    //         "[" + string.Join(",", embedding) + "]";

    //     var sql =
    //         """
    //         INSERT INTO document_chunks
    //         (id, content, embedding)
    //         VALUES
    //         (@Id, @Content, @Embedding::vector)
    //         """;

    //     await conn.ExecuteAsync(
    //         sql,
    //         new
    //         {
    //             Id = Guid.NewGuid(),
    //             Content = content,
    //             Embedding = vectorString
    //         });
    // }




    public async Task SaveChunk(
        string content,
        List<float> embedding,
        string category)
    {
        var connString =
            _config.GetConnectionString(
                "DefaultConnection");

        await using var conn =
            new NpgsqlConnection(connString);

        await conn.OpenAsync();

        var vectorString =
            "[" + string.Join(",", embedding) + "]";

        var sql =
            """
            INSERT INTO document_chunks
            (id, content, embedding, category)
            VALUES
            (@Id, @Content,
            CAST(@Embedding AS vector),
            @Category)
            """;

        await conn.ExecuteAsync(
            sql,
            new
            {
                Id = Guid.NewGuid(),
                Content = content,
                Embedding = vectorString,
                Category = category
            });
    }
    
    // public async Task<List<string>>
    // SearchSimilar(
    //     List<float> embedding,
    //     string category,
    //     int limit = 3)
    // {
    //     var connString =
    //         _config.GetConnectionString(
    //             "DefaultConnection");

    //     await using var conn =
    //         new NpgsqlConnection(connString);

    //     await conn.OpenAsync();

    //     var vectorString =
    //         "[" + string.Join(",", embedding) + "]";

    //     var sql =
    //         """
    //         SELECT content
    //         FROM document_chunks
    //         WHERE category = @Category
    //         ORDER BY embedding <=> CAST(@Embedding AS vector)
    //         LIMIT @Limit
    //         """;

    //     var result =
    //         await conn.QueryAsync<string>(
    //             sql,
    //             new
    //             {
    //                 Embedding = vectorString,
    //                 Category = category,
    //                 Limit = limit
    //             });

    //     return result.ToList();
    // }
        public async Task<List<SearchResult>>
        SearchSimilar(
            List<float> embedding,
            int limit = 5)
        {
            var connString =
                _config.GetConnectionString(
                    "DefaultConnection");

            await using var conn =
                new NpgsqlConnection(connString);

            await conn.OpenAsync();

            var vectorString =
                "[" + string.Join(",", embedding) + "]";

            var sql =
                """
                SELECT
                    content AS Content,
                    category AS Category,
                    embedding <=> CAST(@Embedding AS vector)
                        AS Distance
                FROM document_chunks
                ORDER BY embedding <=> CAST(@Embedding AS vector)
                LIMIT @Limit
                """;

            var result =
                await conn.QueryAsync<SearchResult>(
                    
                    sql,
                    new
                    {
                        Embedding = vectorString,
                        Limit = limit
                    });

            return result
                .Where(x => x.Distance < 0.4)
                .ToList();
        }



    public async Task<List<HybridSearchResult>>
        HybridSearch(
            string question,
            List<float> embedding,
            int limit = 5)
        {
            var connString =
                _config.GetConnectionString(
                    "DefaultConnection");

            await using var conn =
                new NpgsqlConnection(connString);

            await conn.OpenAsync();

            var vectorString =
                "[" + string.Join(",", embedding) + "]";

            var sql =
                """
                SELECT
                    content AS Content,
                    category AS Category,

                    embedding <=> CAST(@Embedding AS vector)
                        AS Distance,

                    ts_rank(
                        search_vector,
                        plainto_tsquery(
                            'simple',
                            @Question)
                    ) AS KeywordRank

                FROM document_chunks

                ORDER BY
                    (
                        (1 - (embedding <=> CAST(@Embedding AS vector)))
                        * 0.7
                    )
                    +
                    (
                        ts_rank(
                            search_vector,
                            plainto_tsquery(
                                'simple',
                                @Question)
                        ) * 0.3
                    )
                    DESC

                LIMIT @Limit
                """;

            var results =
                await conn.QueryAsync<
                    HybridSearchResult>(
                    sql,
                    new
                    {
                        Question = question,
                        Embedding = vectorString,
                        Limit = limit
                    });

            return results.ToList();
        }

}
namespace RAGPERSONER.Models;

public class HybridSearchResult
{
    public string Content { get; set; } = "";
    public string Category { get; set; } = "";
    public double Distance { get; set; }
    public double KeywordRank { get; set; }
    public double FinalScore { get; set; }
}



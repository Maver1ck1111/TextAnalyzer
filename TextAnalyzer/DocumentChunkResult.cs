namespace TextAnalyzer
{
    public class DocumentChunkResult
    {
        public string FileName { get; set; }
        public Dictionary<string, int> WordCounts { get; set; }
        public int TotalWords { get; set; }
    }
}

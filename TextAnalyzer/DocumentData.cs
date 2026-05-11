namespace TextAnalyzer
{
    public class DocumentData
    {
        public string FileName { get; set; }
        public Dictionary<string, int> WordCounts { get; set; }
        public int TotalWords { get; set; }
    }
}

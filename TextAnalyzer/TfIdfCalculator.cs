
namespace TextAnalyzer
{
    public static class TfIdfCalculator
    {
        public static Dictionary<string, int> ComputeDocumentFrequency(IEnumerable<DocumentData> documents)
        {
            var df = new Dictionary<string, int>();

            foreach (var doc in documents)
            {
                foreach (var word in doc.WordCounts.Keys)
                {
                    if (!df.TryAdd(word, 1))
                        df[word]++;
                }
            }

            return df;
        }

        public static Dictionary<string, double> ComputeIdf(Dictionary<string, int> df, int totalDocs)
        {
            var idf = new Dictionary<string, double>(df.Count);

            foreach (var kv in df)
            {
                idf[kv.Key] = Math.Log((double)totalDocs / kv.Value);
            }

            return idf;
        }

        public static List<(string FileName, Dictionary<string, double> Vector)>
            ComputeTfIdfVectors(
                IEnumerable<DocumentData> docs,
                Dictionary<string, double> idf)
        {
            var result = new List<(string, Dictionary<string, double>)>();

            foreach (var doc in docs)
            {
                var vector = new Dictionary<string, double>(doc.WordCounts.Count);

                foreach (var w in doc.WordCounts)
                {
                    vector[w.Key] = ((double)w.Value / doc.TotalWords) * idf[w.Key];
                }

                result.Add((doc.FileName, vector));
            }

            return result;
        }
    }
}

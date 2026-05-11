using System.Diagnostics;
using System.Text;

namespace TextAnalyzer
{
    public static class SequentioalTextAnalizer
    {
        public static void Start(string folderPath)
        {
            string[] filePaths = Directory.GetFiles(folderPath);
            var sw = Stopwatch.StartNew();

            var documents = new List<DocumentData>();

            char[] buffer = new char[4096];

            foreach (var filePath in filePaths)
            {
                var wordCounts = new Dictionary<string, int>();
                int totalWords = 0;
                var sb = new StringBuilder();

                using (var reader = new StreamReader(filePath))
                {
                    int read;
                    while ((read = reader.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        sb.Append(buffer, 0, read);

                        int lastSpace = -1;
                        for (int i = sb.Length - 1; i >= 0; i--)
                        {
                            if (sb[i] == ' ')
                            {
                                lastSpace = i;
                                break;
                            }
                        }

                        if (lastSpace != -1)
                        {
                            string chunk = sb.ToString(0, lastSpace);
                            sb.Remove(0, lastSpace + 1);

                            totalWords += ProcessChunk(chunk, wordCounts);
                        }
                    }

                    if (sb.Length > 0)
                    {
                        totalWords += ProcessChunk(sb.ToString(), wordCounts);
                    }
                }

                documents.Add(new DocumentData
                {
                    FileName = Path.GetFileName(filePath),
                    WordCounts = wordCounts,
                    TotalWords = totalWords
                });
            }

            var df = TfIdfCalculator.ComputeDocumentFrequency(documents);
            var idf = TfIdfCalculator.ComputeIdf(df, documents.Count);
            var tfidfVectors = TfIdfCalculator.ComputeTfIdfVectors(documents, idf);

            var results = new List<Result>();

            foreach (var doc in tfidfVectors)
            {
                double bestSimilarity = -1.0;
                string? bestFileName = null;

                foreach (var other in tfidfVectors)
                {
                    if (doc.FileName == other.FileName) continue;

                    double similarity = CosineSimilarity.Calculate(doc.Vector, other.Vector);

                    if (similarity > bestSimilarity)
                    {
                        bestSimilarity = similarity;
                        bestFileName = other.FileName;
                    }
                }

                results.Add(new Result
                {
                    FirstFile = doc.FileName,
                    SecondFile = bestFileName,
                    Similarity = bestSimilarity
                });
            }

            sw.Stop();

            Console.WriteLine("\n=== RESULTS (SEQUENTIAL) ===");
            foreach (var r in results)
            {
                Console.WriteLine($"{r.FirstFile} -> {r.SecondFile} ({r.Similarity:F4})");
            }

            Console.WriteLine("----------------------------");
            Console.WriteLine($"Time: {sw.Elapsed.TotalSeconds:F2}s");
            Console.WriteLine($"Docs: {documents.Count}");
            Console.WriteLine($"Unique words (DF): {df.Count}");
        }

        private static int ProcessChunk(string text, Dictionary<string, int> counts)
        {
            var words = TextNormilizer.Preproccessing(text);
            foreach (var w in words)
            {
                if (!counts.TryAdd(w, 1))
                    counts[w]++;
            }
            return words.Length;
        }
    }
}

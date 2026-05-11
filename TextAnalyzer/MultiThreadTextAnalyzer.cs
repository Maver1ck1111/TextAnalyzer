using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;
using System.Threading.Channels;

namespace TextAnalyzer
{
    public static class MultiThreadTextAnalyzer
    {
        public static async Task Start(string folderPath, int producerCount, int consumerCount)
        {
            int totalThreads = consumerCount + producerCount;

            string[] filePaths = Directory.GetFiles(folderPath);

            var sw = Stopwatch.StartNew();

            var channel = Channel.CreateBounded<TextChunk>(new BoundedChannelOptions(1000)
            {
                FullMode = BoundedChannelFullMode.Wait
            });

            var producer = Parallel.ForEachAsync(
                filePaths,
                new ParallelOptions { MaxDegreeOfParallelism = producerCount },
                async (filePath, ct) =>
                {
                    using var reader = new StreamReader(filePath);
                    var sb = new StringBuilder();
                    char[] buffer = new char[4096];
                    int read;

                    while ((read = await reader.ReadAsync(buffer, 0, buffer.Length)) > 0)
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
                            var safeChunk = sb.ToString(0, lastSpace);
                            sb.Remove(0, lastSpace + 1);

                            await channel.Writer.WriteAsync(
                                new TextChunk(Path.GetFileName(filePath), safeChunk),
                                ct);
                        }
                    }

                    if (sb.Length > 0)
                    {
                        await channel.Writer.WriteAsync(
                            new TextChunk(Path.GetFileName(filePath), sb.ToString()),
                            ct);
                    }
                });

            var partialResults = new ConcurrentBag<DocumentChunkResult>();

            var consumers = Enumerable.Range(0, consumerCount)
                .Select(_ => Task.Run(async () =>
                {
                    await foreach (var chunk in channel.Reader.ReadAllAsync())
                    {
                        var words = TextNormilizer.Preproccessing(chunk.Content);

                        var counts = new Dictionary<string, int>();

                        foreach (var w in words)
                        {
                            if (!counts.TryAdd(w, 1))
                                counts[w]++;
                        }

                        partialResults.Add(new DocumentChunkResult
                        {
                            FileName = chunk.FileName,
                            WordCounts = counts,
                            TotalWords = words.Length
                        });
                    }
                }))
                .ToArray();

            await producer;
            channel.Writer.Complete();
            await Task.WhenAll(consumers);

            var documents = partialResults
                .AsParallel()
                .WithDegreeOfParallelism(totalThreads)
                .GroupBy(x => x.FileName)
                .Select(group =>
                {
                    var merged = new Dictionary<string, int>();
                    int totalWords = 0;

                    foreach (var chunk in group)
                    {
                        totalWords += chunk.TotalWords;

                        foreach (var kv in chunk.WordCounts)
                        {
                            if (!merged.TryAdd(kv.Key, kv.Value))
                                merged[kv.Key] += kv.Value;
                        }
                    }

                    return new DocumentData
                    {
                        FileName = group.Key,
                        WordCounts = merged,
                        TotalWords = totalWords
                    };
                })
                .ToList();

            var df = TfIdfCalculator.ComputeDocumentFrequency(documents);

            int totalDocs = documents.Count;

            var idf = TfIdfCalculator.ComputeIdf(df, totalDocs);

            var tfidfVectors = TfIdfCalculator.ComputeTfIdfVectors(documents, idf);

            var results = tfidfVectors
                .AsParallel()
                .WithDegreeOfParallelism(totalThreads)
                .Select(doc =>
                {
                    var best = tfidfVectors
                        .Where(x => x.FileName != doc.FileName)
                        .Select(other => new
                        {
                            other.FileName,
                            Similarity = CosineSimilarity.Calculate(doc.Vector, other.Vector)
                        })
                        .OrderByDescending(x => x.Similarity)
                        .FirstOrDefault();

                    return new Result
                    {
                        FirstFile = doc.FileName,
                        SecondFile = best?.FileName,
                        Similarity = best?.Similarity
                    };
                })
                .ToList();

            sw.Stop();

            Console.WriteLine("=== RESULTS ===");

            foreach (var r in results)
                Console.WriteLine($"{r.FirstFile} -> {r.SecondFile} ({r.Similarity:F4})");

            Console.WriteLine($"Time: {sw.Elapsed.TotalSeconds:F2}s");
            Console.WriteLine($"Docs: {documents.Count}");
            Console.WriteLine($"Unique words: {df.Count}");
        }
    }
}

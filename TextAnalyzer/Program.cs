using TextAnalyzer;

public class Program
{
    public static async Task Main()
    {
        await MultiThreadTextAnalyzer.Start(@"D:\BooksDataset3", 12, 24);
        //SequentioalTextAnalizer.Start(@"D:\BooksDataset3");
    }
}
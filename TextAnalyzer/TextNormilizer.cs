using Porter2Stemmer;
using System.Text.RegularExpressions;

namespace TextAnalyzer
{
    public static class TextNormilizer
    {
        private static EnglishPorter2Stemmer stemmer = new EnglishPorter2Stemmer();
        private static HashSet<string> stopWords = [ "i", "me", "my", "myself", "we", "our", "ours", "ourselves", "you", "your", "yours", "yourself", 
            "yourselves", "he", "him", "his", "himself", "she", "her", "hers", "herself", "it", "its", "itself", 
            "they", "them", "their", "theirs", "themselves", "what", "which", 
            "who", "whom", "this", "that", "these", "those", "am", "is", "are", "was", "were", "be", "been", 
            "being", "have", "has", "had", "having", "do", "does", "did", "doing", "a", "an", "the", "and", "but", 
            "if", "or", "because", "as", "until", "while", "of", "at", "by", "for", "with", "about", "against", 
            "between", "into", "through", "during", "before", "after", "above", "below", "to", "from", "up", "down", 
            "in", "out", "on", "off", "over", "under", "again", "further", "then", "once", "here", "there", "when", 
            "where", "why", "how", "all", "any", "both", "each", "few", "more", "most", "other", "some", "such", "no", 
            "nor", "not", "only", "own", "same", "so", "than", "too", "very", "s", "t", "can", "will", "just", "don", 
            "should", "now" ];

        public static string[] Preproccessing(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return Array.Empty<string>();

            string lowerText = text.ToLower();

            MatchCollection matches = Regex.Matches(lowerText, @"[a-z]+");

            var cleanWords = matches
                .Select(m => m.Value)
                .Where(word => !stopWords.Contains(word))
                .Select(word => stemmer.Stem(word).Value)
                .ToArray();

            var bigrams = new List<string>();
            for (int i = 0; i < cleanWords.Length - 1; i++)
            {
                bigrams.Add($"{cleanWords[i]}_{cleanWords[i + 1]}");
            }

            return cleanWords.Concat(bigrams).ToArray();
        }
    }
}

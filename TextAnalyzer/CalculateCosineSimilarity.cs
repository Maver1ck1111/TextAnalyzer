namespace TextAnalyzer
{
    public static class CosineSimilarity
    {
        public static double Calculate(Dictionary<string, double> vectorA, Dictionary<string, double> vectorB)
        {
            double dotProduct = 0;
            double magnitudeA = 0;
            double magnitudeB = 0;

            foreach (var pair in vectorA)
            {
                magnitudeA += Math.Pow(pair.Value, 2);
                if (vectorB.TryGetValue(pair.Key, out double weightB))
                {
                    dotProduct += pair.Value * weightB;
                }
            }

            foreach (var weight in vectorB.Values)
            {
                magnitudeB += Math.Pow(weight, 2);
            }

            double denominator = Math.Sqrt(magnitudeA) * Math.Sqrt(magnitudeB);
            return denominator == 0 ? 0 : dotProduct / denominator;
        }
    }
}

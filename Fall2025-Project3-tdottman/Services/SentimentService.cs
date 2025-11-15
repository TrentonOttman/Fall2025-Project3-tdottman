using VaderSharp2;

namespace Fall2025_Project3_tdottman.Services
{
    public interface ISentimentService
    {
        (double score, string label) AnalyzeSentiment(string text);
    }

    public class SentimentService : ISentimentService
    {
        private readonly SentimentIntensityAnalyzer _analyzer;

        public SentimentService()
        {
            _analyzer = new SentimentIntensityAnalyzer();
        }

        public (double score, string label) AnalyzeSentiment(string text)
        {
            var results = _analyzer.PolarityScores(text);
            var compound = results.Compound;
            string label;
            if (compound >= 0.05) label = "Positive";
            else if (compound <= -0.05) label = "Negative";
            else label = "Neutral";
            return (compound, label);
        }
    }
}
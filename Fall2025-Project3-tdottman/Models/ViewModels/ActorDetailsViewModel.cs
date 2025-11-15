namespace Fall2025_Project3_tdottman.Models.ViewModels
{
    public class ActorDetailsViewModel
    {
        public Actor Actor { get; set; }
        public List<Movie> Movies { get; set; }
        public List<TweetWithSentiment> Tweets { get; set; } = new List<TweetWithSentiment>();
        public double AverageSentiment { get; set; }
        public string SentimentDescription { get; set; }
    }

    public class TweetWithSentiment
    {
        public string Tweet { get; set; }
        public double SentimentScore { get; set; }
        public string SentimentLabel { get; set; }
    }
}
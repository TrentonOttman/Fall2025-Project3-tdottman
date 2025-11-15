namespace Fall2025_Project3_tdottman.Models.ViewModels
{
    public class MovieDetailsViewModel
    {
        public Movie Movie { get; set; }
        public List<Actor> Actors { get; set; }
        public List<ReviewWithSentiment> Reviews { get; set; } = new List<ReviewWithSentiment>();
        public double AverageSentiment { get; set; }
        public string SentimentDescription { get; set; }
    }

    public class ReviewWithSentiment
    {
        public string Review { get; set; }
        public double SentimentScore { get; set; }
        public string SentimentLabel { get; set; }
    }
}
using Fall2025_Project3_dmmather.Models;

namespace Fall2025_Project3_dmmather.ViewModels;

public class ActorDetailsViewModel
{
    public Actor Actor { get; set; } = default!;
    public List<Movie> Movies { get; set; } = new();
    public List<TweetWithSentiment> Tweets { get; set; } = new();
    public string OverallSentiment { get; set; } = string.Empty;
}

public class TweetWithSentiment
{
    public string Tweet { get; set; } = string.Empty;
    public string Sentiment { get; set; } = string.Empty;
    public double CompoundScore { get; set; }
}


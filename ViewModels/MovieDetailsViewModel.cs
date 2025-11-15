using Fall2025_Project3_dmmather.Models;

namespace Fall2025_Project3_dmmather.ViewModels;

public class MovieDetailsViewModel
{
    public Movie Movie { get; set; } = default!;
    public List<Actor> Actors { get; set; } = new();
    public List<ReviewWithSentiment> Reviews { get; set; } = new();
    public string OverallSentiment { get; set; } = string.Empty;
}

public class ReviewWithSentiment
{
    public string Review { get; set; } = string.Empty;
    public string Sentiment { get; set; } = string.Empty;
    public double CompoundScore { get; set; }
}


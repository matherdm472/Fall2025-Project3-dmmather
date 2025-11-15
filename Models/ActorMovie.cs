namespace Fall2025_Project3_dmmather.Models
{
    public class ActorMovie
    {
        public int ActorId { get; set; }
        public int MovieId { get; set; }

        public Actor Actor { get; set; } = default!;
        public Movie Movie { get; set; } = default!;
    }
}
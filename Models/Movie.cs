using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Fall2025_Project3_dmmather.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Url]
        public string IMDBHyperlink { get; set; } = string.Empty;

        [Required]
        public string Genre { get; set; } = string.Empty;

        [Required]
        [Range(1888, 2099)] // Oldest movie is 1888
        public int YearOfRelease { get; set; }

        // Store the Poster as a byte array in the database
        public byte[]? Poster { get; set; }

        // Navigation property for the many-to-many relationship
        public ICollection<ActorMovie> ActorMovies { get; set; } = new List<ActorMovie>();
    }
}
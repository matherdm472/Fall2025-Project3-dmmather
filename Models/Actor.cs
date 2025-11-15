using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Fall2025_Project3_dmmather.Models
{
    public class Actor
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [Range(1, 150)]
        public int Age { get; set; }

        [Required]
        [Url]
        public string IMDBHyperlink { get; set; } = string.Empty;

        // Store the Photo as a byte array in the database
        public byte[]? Photo { get; set; }

        // Navigation property for the many-to-many relationship
        public ICollection<ActorMovie> ActorMovies { get; set; } = new List<ActorMovie>();
    }
}
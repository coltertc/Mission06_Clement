using System.ComponentModel.DataAnnotations;

namespace Mission06_Clement.Models
{
    // Model representing a single movie in the collection.
    public class Movie
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Category { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public int Year { get; set; }
        [Required]
        public string Director { get; set; }
        [Required]
        public string Rating { get; set; }
        // Whether the movie was edited (e.g., for TV); optional.
        public bool? Edited { get; set; }
        // Person the movie was lent to; optional.
        public string? LentTo { get; set; }
        [MaxLength(25)]
        // Short notes; optional, max 25 characters.
        public string? Notes { get; set; }
    }
}

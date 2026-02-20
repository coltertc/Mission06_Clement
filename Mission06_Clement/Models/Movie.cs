using System.ComponentModel.DataAnnotations;

namespace Mission06_Clement.Models
{
    // Model representing a single movie in the collection.
    public class Movie
    {
        [Key]
        [Required]
        public int MovieId { get; set; }
        // Foreign key to the Categories table; links this movie to a category.
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        [Range(1888, 2100, ErrorMessage = "Year must be 1888 or later.")]
        public int Year { get; set; }
        // Director name; optional.
        public string? Director { get; set; }
        // Rating (e.g. G, PG, PG-13, R); optional.
        public string? Rating { get; set; }
        [Required]
        // Whether the movie was edited (e.g., for TV); required.
        public bool Edited { get; set; }
        // Person the movie was lent to; optional.
        public string? LentTo { get; set; }
        [Required]
        // Whether the movie has been copied to Plex; required.
        public bool CopiedToPlex { get; set; }
        // Short notes; optional, max 25 characters.
        [MaxLength(25)]
        public string? Notes { get; set; }
    }
}

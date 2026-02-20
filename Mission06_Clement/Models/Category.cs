using System.ComponentModel.DataAnnotations;

namespace Mission06_Clement.Models
{
    // Lookup table for movie categories (e.g. Comedy, Drama); seeded in the database.
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
    }
}

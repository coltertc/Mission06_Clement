using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

namespace Mission06_Clement.Models
{
    // EF Core database context for the movie collection.
    public class MovieCollectionContext : DbContext
    {
        // Configures the context with the given options (e.g., connection string).
        public MovieCollectionContext(DbContextOptions<MovieCollectionContext> options) : base(options)
        { }

        // The Movies table in the database.
        public DbSet<Movie> Movies { get; set; }
        // The Categories lookup table (seeded with predefined categories).
        public DbSet<Category> Categories { get; set; }

        // Seeds the Categories table with initial category data.
        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Miscellaneous" },
                new Category { CategoryId = 2, CategoryName = "Drama" },
                new Category { CategoryId = 3, CategoryName = "Television" },
                new Category { CategoryId = 4, CategoryName = "Horror/Suspense" },
                new Category { CategoryId = 5, CategoryName = "Comedy" },
                new Category { CategoryId = 6, CategoryName = "Family" },
                new Category { CategoryId = 7, CategoryName = "Action/Adventure" },
                new Category { CategoryId = 8, CategoryName = "VHS" }
            );
        }
    }
}

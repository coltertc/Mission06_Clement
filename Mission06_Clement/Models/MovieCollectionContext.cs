using Microsoft.EntityFrameworkCore;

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
    }
}

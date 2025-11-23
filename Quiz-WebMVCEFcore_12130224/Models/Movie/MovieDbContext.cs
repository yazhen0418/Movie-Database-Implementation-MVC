using Microsoft.EntityFrameworkCore;
using Quiz_WebMVCEFcore_12130224.add;
namespace Quiz_WebMVCEFcore_12130224.Models.Movie
{
    public class MovieDbContext:DbContext
    {
        public MovieDbContext(DbContextOptions<MovieDbContext> options)
            : base(options)
        {

        }
         public DbSet<Movie> Movies { get; set; }
        public DbSet<Quiz_WebMVCEFcore_12130224.add.EFCoreReposity> EFCoreReposity { get; set; } = default!;
    }
}

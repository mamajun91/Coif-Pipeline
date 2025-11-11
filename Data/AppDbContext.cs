using Microsoft.EntityFrameworkCore;
using coif.Entities;

namespace coif.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<Coiffeur> Coiffeurs { get; set; } = null!;
    }
}

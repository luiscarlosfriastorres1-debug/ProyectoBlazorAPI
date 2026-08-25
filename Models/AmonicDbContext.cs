using Microsoft.EntityFrameworkCore;

namespace ProyectoAmonicAPI.Models
{
    public class AmonicDbContext : DbContext
    {
        public AmonicDbContext(DbContextOptions<AmonicDbContext> options)
            : base(options)
        {

        }

        public DbSet<Countries> Countries => Set<Countries>();
        public DbSet<Users> Users => Set<Users>();
        public DbSet<Offices> Offices => Set<Offices>();
    }
}

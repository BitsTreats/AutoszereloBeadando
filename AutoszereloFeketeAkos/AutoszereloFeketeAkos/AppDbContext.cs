using AutoszereloFeketeAkosApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoszereloFeketeAkosApi
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) { }

        public DbSet<Client> Clients => Set<Client>();

        public DbSet<Work> WorkList => Set<Work>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Client>().HasKey(client => client.ClientNum);
            modelBuilder.Entity<Work>()
                .HasOne<Client>();
        }
    }
}

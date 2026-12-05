using AutoszereloFeketeAkosApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoszereloFeketeAkosApi
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Client> Clients => Set<Client>();

        public DbSet<Job> JobList => Set<Job>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Client>().HasKey(client => client.ClientNum);
            modelBuilder.Entity<Job>()
                .HasOne<Client>()
                .WithMany()
                .HasForeignKey(job => job.ClientNum);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using PeripheralStore.Api.Models;

namespace PeripheralStore.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        { }

        public DbSet<Peripheral> Peripherals { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Peripheral>()
                .HasIndex(p => p.Name);
            base.OnModelCreating(modelBuilder);
        }
    }
}

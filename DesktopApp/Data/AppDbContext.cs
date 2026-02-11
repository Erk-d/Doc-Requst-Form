using Microsoft.EntityFrameworkCore;
using DesktopApp.Models;

namespace DesktopApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<RequestModel> Requests { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        
        // This constructor is optional, but helpful if you want to instantiate the context without DI for testing or design-time tools
        public AppDbContext() { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
               // Fallback for design-time tools if no DI is available
                optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=DocRequestDB;Trusted_Connection=True;MultipleActiveResultSets=true");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Explicitly configuring the Primary Key
            // If RequestModel doesn't have an ID property, we would need to add one or configure a composite key.
            // Assuming RequestModel needs an Id property added if it doesn't have one.
             modelBuilder.Entity<RequestModel>().HasKey(r => r.Id);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using DesktopApp.Models;

namespace DesktopApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<EwrRequest> EwrRequests { get; set; }
        public DbSet<EcnRequest> EcnRequests { get; set; }
        public DbSet<DevRequest> DevRequests { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        
        public AppDbContext() { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Fall back to appsettings.json connection string (single source of truth)
                string connectionString = "Data Source=requests.db";
                try
                {
                    var appSettingsPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
                    if (System.IO.File.Exists(appSettingsPath))
                    {
                        var json = System.Text.Json.JsonDocument.Parse(System.IO.File.ReadAllText(appSettingsPath));
                        if (json.RootElement.TryGetProperty("ConnectionStrings", out var connStrings)
                            && connStrings.TryGetProperty("DefaultConnection", out var defaultConn))
                        {
                            connectionString = defaultConn.GetString() ?? connectionString;
                        }
                    }
                }
                catch { /* Use default */ }

                optionsBuilder.UseSqlite(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<EwrRequest>().HasKey(r => r.Id);
            modelBuilder.Entity<EcnRequest>().HasKey(r => r.Id);
            modelBuilder.Entity<DevRequest>().HasKey(r => r.Id);
        }
    }
}

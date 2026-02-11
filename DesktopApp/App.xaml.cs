using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using DesktopApp.Data;
using DesktopApp.Services;

namespace DesktopApp;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    public IServiceProvider ServiceProvider { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var serviceCollection = new ServiceCollection();
        ConfigureServices(serviceCollection);

        ServiceProvider = serviceCollection.BuildServiceProvider();

        var landingWindow = ServiceProvider.GetRequiredService<LandingWindow>();
        landingWindow.Show();
    }

    private void ConfigureServices(IServiceCollection services)
    {
        // Configuration
        // In a strictly WPF app without Host builder, we might load config manually.
        // For simplicity, we can trust the DbContext OnConfiguring fallback or load config here.
        
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=DocRequestDB;Trusted_Connection=True;MultipleActiveResultSets=true"));

        services.AddTransient<RequestService>();
        services.AddTransient<WrikeService>();
        
        // Register Windows if we want DI in them
        services.AddTransient<MainWindow>();
        services.AddTransient<LandingWindow>();
        services.AddTransient<EngineeringRequestWindow>();
        services.AddTransient<DashboardWindow>();
    }
}


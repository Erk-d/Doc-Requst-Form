using System;
using System.IO;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using DesktopApp.Data;
using DesktopApp.Services;
using Serilog;

namespace DesktopApp;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    public IServiceProvider ServiceProvider { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        // Initialize Serilog
        string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs", "app-.log");
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.File(logPath, rollingInterval: RollingInterval.Day)
            .CreateLogger();

        Log.Information("Application starting up");

        // Global Exception Handling
        this.DispatcherUnhandledException += App_DispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

        base.OnStartup(e);

        try
        {
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);

            ServiceProvider = serviceCollection.BuildServiceProvider();

            // Ensure database is created/migrated
            using (var scope = ServiceProvider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.Migrate();

                // Enable WAL mode + busy timeout for multi-user network share access
                db.Database.ExecuteSqlRaw("PRAGMA journal_mode=WAL;");
                db.Database.ExecuteSqlRaw("PRAGMA busy_timeout=5000;");
            }

            // One-time migration: move bearer token from appsettings.json → secure storage
            MigrateBearerTokenToSecureStorage();

            var dashboardWindow = ServiceProvider.GetRequiredService<DashboardWindow>();
            dashboardWindow.Show();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Application start-up failed");
            MessageBox.Show($"Fatal error during startup: {ex.Message}\n\nCheck logs for details.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Log.Information("Application shutting down");
        Log.CloseAndFlush();
        base.OnExit(e);
    }

    private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
    {
        Log.Error(e.Exception, "Unhandled UI Exception");
        MessageBox.Show($"An unexpected error occurred: {e.Exception.Message}\n\nDetails have been logged.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }

    private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
        {
            Log.Fatal(ex, "Unhandled Non-UI Exception");
        }
    }

    private void ConfigureServices(IServiceCollection services)
    {
        // Read connection string from appsettings.json (single source of truth)
        string connectionString = "Data Source=requests.db"; // fallback default
        try
        {
            var appSettingsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
            if (File.Exists(appSettingsPath))
            {
                var json = System.Text.Json.JsonDocument.Parse(File.ReadAllText(appSettingsPath));
                if (json.RootElement.TryGetProperty("ConnectionStrings", out var connStrings)
                    && connStrings.TryGetProperty("DefaultConnection", out var defaultConn))
                {
                    connectionString = defaultConn.GetString() ?? connectionString;
                }
            }
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "Failed to read appsettings.json, using default connection string");
        }

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddTransient<RequestService>();
        services.AddSingleton<SecureStorageService>();
        services.AddTransient<WrikeService>();
        services.AddTransient<AccessImportService>();
        
        // Register Windows if we want DI in them
        services.AddTransient<EcnRequestWindow>();
        services.AddTransient<EngineeringRequestWindow>();
        services.AddTransient<DashboardWindow>();
        
        // Logging
        services.AddLogging(loggingBuilder => loggingBuilder.AddSerilog(dispose: true));
    }

    /// <summary>
    /// One-time migration: if the bearer token is still in appsettings.json (legacy location),
    /// move it to DPAPI-encrypted secure storage and remove it from the config file.
    /// </summary>
    private void MigrateBearerTokenToSecureStorage()
    {
        try
        {
            var secureStorage = ServiceProvider.GetRequiredService<SecureStorageService>();

            // If already migrated, nothing to do
            if (secureStorage.HasSecret(WrikeService.TokenKey))
            {
                Log.Debug("Wrike bearer token already in secure storage — skipping migration");
                return;
            }

            // Check if appsettings.json still has the token
            var appSettingsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
            if (!File.Exists(appSettingsPath)) return;

            var text = File.ReadAllText(appSettingsPath);
            using var doc = System.Text.Json.JsonDocument.Parse(text);
            if (!doc.RootElement.TryGetProperty("WrikeSettings", out var settings)) return;
            if (!settings.TryGetProperty("BearerToken", out var tokenProp)) return;

            var token = tokenProp.GetString();
            if (string.IsNullOrWhiteSpace(token)) return;

            // Store in secure storage
            secureStorage.StoreSecret(WrikeService.TokenKey, token);
            Log.Information("Migrated Wrike bearer token from appsettings.json to secure storage");

            // Remove token from appsettings.json by rewriting without it
            var jsonObj = System.Text.Json.Nodes.JsonNode.Parse(text);
            if (jsonObj is System.Text.Json.Nodes.JsonObject root
                && root["WrikeSettings"] is System.Text.Json.Nodes.JsonObject wrikeObj)
            {
                wrikeObj.Remove("BearerToken");
                var options = new System.Text.Json.JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(appSettingsPath, root.ToJsonString(options));
                Log.Information("Removed bearer token from appsettings.json");
            }
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "Failed to migrate bearer token — user can set it up manually via Settings");
        }
    }
}


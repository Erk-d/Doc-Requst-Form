using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using DesktopApp.Models;

namespace DesktopApp
{
    public partial class LandingWindow : Window
    {
        private readonly IServiceProvider _serviceProvider;

        public LandingWindow(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
        }

        private void btnECN_Click(object sender, RoutedEventArgs e)
        {
            OpenForm("ECN");
        }

        private void btnDeviation_Click(object sender, RoutedEventArgs e)
        {
            OpenForm("Deviation");
        }

        private void btnWorkRequest_Click(object sender, RoutedEventArgs e)
        {
            // Use DI to resolve the window (uses the parameterless constructor)
            var form = _serviceProvider.GetRequiredService<EngineeringRequestWindow>();
            form.Show();
            this.Close();
        }

        private void btnDashboard_Click(object sender, RoutedEventArgs e)
        {
            var dashboard = _serviceProvider.GetRequiredService<DashboardWindow>();
            dashboard.Show();
            this.Close();
        }

        private void OpenForm(string type)
        {
            // For now, MainWindow is still manually created until we refactor it to use DI fully
            // If MainWindow needs services, we can retrieve them here and pass them, 
            // or use ActivatorUtilities.CreateInstance<MainWindow>(_serviceProvider, type);
            var form = new MainWindow(type); 
            form.Show();
            this.Close(); 
        }
    }
}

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
            var form = ActivatorUtilities.CreateInstance<EcnRequestWindow>(_serviceProvider, "ECN");
            form.Show();
            this.Close();
        }

        private void btnDeviation_Click(object sender, RoutedEventArgs e)
        {
            var form = ActivatorUtilities.CreateInstance<EcnRequestWindow>(_serviceProvider, "DEV");
            form.Show();
            this.Close();
        }

        private void btnWorkRequest_Click(object sender, RoutedEventArgs e)
        {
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
    }
}

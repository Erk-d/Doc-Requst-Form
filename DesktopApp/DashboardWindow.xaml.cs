using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DesktopApp.Models;
using DesktopApp.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DesktopApp
{
    public partial class DashboardWindow : Window
    {
        private readonly RequestService _requestService;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<DashboardWindow> _logger;
        private List<RequestModel> _allRequests = new List<RequestModel>();

        public DashboardWindow(RequestService requestService, IServiceProvider serviceProvider, ILogger<DashboardWindow> logger)
        {
            InitializeComponent();
            _requestService = requestService;
            _serviceProvider = serviceProvider;
            _logger = logger;
            _logger.LogInformation("Dashboard window initialized");
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                _logger.LogDebug("Loading data from RequestService");
                _allRequests = (await _requestService.GetAllRequestsAsync()).ToList();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading data in Dashboard");
                MessageBox.Show($"Error loading data: {ex.Message}");
            }
        }

        private void ApplyFilter()
        {
            string filter = txtSearch?.Text?.ToLower() ?? "";
            
            var ewrList = _allRequests.Where(r => r.RequestType == "EWR");
            var ecnList = _allRequests.Where(r => r.RequestType == "ECN" || r.RequestType == "DEV");

            if (!string.IsNullOrWhiteSpace(filter))
            {
                ewrList = ewrList.Where(r => 
                    (r.EwrNumber?.ToLower().Contains(filter) ?? false) ||
                    (r.RequestTitle?.ToLower().Contains(filter) ?? false) ||
                    (r.Project?.ToLower().Contains(filter) ?? false) ||
                    (r.AssignedTo?.ToLower().Contains(filter) ?? false) ||
                    (r.PreparedBy?.ToLower().Contains(filter) ?? false) ||
                    (r.RequestedBy?.ToLower().Contains(filter) ?? false)
                );

                ecnList = ecnList.Where(r => 
                    (r.EcnNumber?.ToLower().Contains(filter) ?? false) ||
                    (r.DevNumber?.ToLower().Contains(filter) ?? false) ||
                    (r.RequestTitle?.ToLower().Contains(filter) ?? false) ||
                    (r.DocumentAffected?.ToLower().Contains(filter) ?? false) ||
                    (r.PreparedBy?.ToLower().Contains(filter) ?? false) ||
                    (r.RequestedBy?.ToLower().Contains(filter) ?? false)
                );
            }

            dgEwrRequests.ItemsSource = ewrList.ToList();
            dgEcnRequests.ItemsSource = ecnList.ToList();
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogInformation("Refresh clicked");
            LoadData();
        }

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogInformation("Create New Request clicked, opening menu");
            if (btnCreate.ContextMenu != null)
            {
                btnCreate.ContextMenu.PlacementTarget = btnCreate;
                btnCreate.ContextMenu.IsOpen = true;
            }
        }

        private void MenuCreateECN_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogInformation("Creating New ECN");
            var request = new RequestModel { RequestDate = DateTime.Now, RequestType = "ECN" };
            OpenEditWindow(request);
        }

        private void MenuCreateEWR_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogInformation("Creating New EWR");
            var request = new RequestModel { RequestDate = DateTime.Now, RequestType = "EWR" };
            OpenEditWindow(request);
        }

        private void MenuCreateDEV_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogInformation("Creating New DEV");
            var request = new RequestModel { RequestDate = DateTime.Now, RequestType = "DEV" };
            OpenEditWindow(request);
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selectedRequest = GetSelectedRequest();
            if (selectedRequest != null)
            {
                _logger.LogInformation("Edit clicked for Request ID: {Id}, Type: {Type}", selectedRequest.Id, selectedRequest.RequestType);
                OpenEditWindow(selectedRequest);
            }
            else
            {
                MessageBox.Show("Please select a request to edit.");
            }
        }

        private void btnExport_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogInformation("Export to Excel clicked");
            MessageBox.Show("Export to Excel is coming soon!", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnFeedback_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _logger.LogInformation("Feedback clicked");
                string mailto = "mailto:edavies@dwyeromega.com?subject=Doc%20Request%20Form%20Feedback";
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = mailto,
                    UseShellExecute = true
                };
                System.Diagnostics.Process.Start(psi);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error opening feedback email");
                MessageBox.Show($"Error opening email client: {ex.Message}");
            }
        }

        private void dgRequests_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var selectedRequest = GetSelectedRequest();
            if (selectedRequest != null)
            {
                OpenEditWindow(selectedRequest);
            }
        }

        private RequestModel? GetSelectedRequest()
        {
            // Return selection from the active tab's grid
            if (tcRequests.SelectedIndex == 0) // EWR
            {
                return dgEwrRequests.SelectedItem as RequestModel;
            }
            else // ECN
            {
                return dgEcnRequests.SelectedItem as RequestModel;
            }
        }

        private void OpenEditWindow(RequestModel request)
        {
            try 
            {
                Window window;
                bool isNew = request.Id == 0;

                if (request.RequestType == "EWR")
                {
                    if (isNew)
                        window = ActivatorUtilities.CreateInstance<EngineeringRequestWindow>(_serviceProvider);
                    else
                        window = ActivatorUtilities.CreateInstance<EngineeringRequestWindow>(_serviceProvider, request);
                }
                else
                {
                    // ECN or DEV
                    if (isNew)
                        window = ActivatorUtilities.CreateInstance<EcnRequestWindow>(_serviceProvider, request.RequestType ?? "ECN");
                    else
                        window = ActivatorUtilities.CreateInstance<EcnRequestWindow>(_serviceProvider, request);
                }

                window.Owner = this;
                window.ShowDialog();
                LoadData();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error opening edit window");
                MessageBox.Show($"Error opening request form: {ex.Message}");
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private async void btnImport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _logger.LogInformation("Import Access Data clicked");
                var importer = _serviceProvider.GetRequiredService<AccessImportService>();
                
                // Let the user browse for the Access database file
                var dlg = new Microsoft.Win32.OpenFileDialog
                {
                    Title = "Select Access Database File",
                    Filter = "Access Database Files (*.mdb;*.accdb)|*.mdb;*.accdb|All files (*.*)|*.*",
                    DefaultExt = ".mdb"
                };

                if (dlg.ShowDialog() != true)
                {
                    _logger.LogInformation("Import cancelled by user");
                    return;
                }

                string mdbPath = dlg.FileName;

                btnImport.IsEnabled = false;
                btnImport.Content = "Importing...";

                var result = await importer.ImportData(mdbPath, _requestService);

                _logger.LogInformation("Import complete: {Imported} imported, {Skipped} skipped, {Total} total read",
                    result.Imported, result.Skipped, result.TotalRead);

                string message = $"Import complete!\n\n" +
                    $"  • Records imported: {result.Imported}\n" +
                    $"  • Duplicates skipped: {result.Skipped}\n" +
                    $"  • Total records read: {result.TotalRead}";
                MessageBox.Show(message, "Import Results", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Import failed");
                MessageBox.Show($"Import failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                btnImport.IsEnabled = true;
                btnImport.Content = "Import Access";
            }
        }
        private void btnSettings_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogInformation("Settings button clicked");
            try
            {
                var wrikeService = _serviceProvider.GetRequiredService<WrikeService>();
                var secureStorage = _serviceProvider.GetRequiredService<SecureStorageService>();
                
                string statusMessage = wrikeService.IsConfigured
                    ? "✅ Wrike token is configured."
                    : "⚠️ Wrike token is NOT configured. Wrike integration is disabled.";

                var result = MessageBox.Show(
                    $"{statusMessage}\n\n" +
                    "Would you like to update your Wrike API Bearer Token?\n\n" +
                    "The token will be encrypted and tied to your Windows login — " +
                    "only you can access it on this machine.",
                    "Settings — Wrike Configuration",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    // Simple input dialog via a small Window
                    var inputWindow = new Window
                    {
                        Title = "Enter Wrike Bearer Token",
                        Width = 600,
                        Height = 180,
                        WindowStartupLocation = WindowStartupLocation.CenterOwner,
                        Owner = this,
                        ResizeMode = ResizeMode.NoResize
                    };

                    var panel = new System.Windows.Controls.StackPanel { Margin = new Thickness(15) };
                    panel.Children.Add(new System.Windows.Controls.TextBlock
                    {
                        Text = "Paste your Wrike API Bearer Token below:",
                        Margin = new Thickness(0, 0, 0, 8)
                    });

                    var tokenBox = new System.Windows.Controls.PasswordBox
                    {
                        Height = 30,
                        FontSize = 14,
                        Margin = new Thickness(0, 0, 0, 12)
                    };
                    panel.Children.Add(tokenBox);

                    var btnSave = new System.Windows.Controls.Button
                    {
                        Content = "Save Token",
                        Width = 120,
                        Height = 32,
                        HorizontalAlignment = HorizontalAlignment.Right,
                        FontWeight = FontWeights.Bold,
                        Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 51, 102)),
                        Foreground = System.Windows.Media.Brushes.White
                    };
                    btnSave.Click += (s, args) =>
                    {
                        if (string.IsNullOrWhiteSpace(tokenBox.Password))
                        {
                            MessageBox.Show("Token cannot be empty.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        wrikeService.ConfigureBearerToken(tokenBox.Password);
                        MessageBox.Show("✅ Wrike token saved and encrypted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        inputWindow.Close();
                    };
                    panel.Children.Add(btnSave);

                    inputWindow.Content = panel;
                    inputWindow.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Settings");
                MessageBox.Show($"Error: {ex.Message}", "Settings Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

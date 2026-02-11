using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using DesktopApp.Models;
using DesktopApp.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DesktopApp
{
    public partial class DashboardWindow : Window
    {
        private readonly RequestService _requestService;
        private readonly IServiceProvider _serviceProvider;

        public DashboardWindow(RequestService requestService, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _requestService = requestService;
            _serviceProvider = serviceProvider;
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                var requests = await _requestService.GetAllRequestsAsync();
                dgRequests.ItemsSource = requests;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}");
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgRequests.SelectedItem is RequestModel selectedRequest)
            {
                OpenEditWindow(selectedRequest);
            }
            else
            {
                MessageBox.Show("Please select a request to edit.");
            }
        }

        private void dgRequests_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgRequests.SelectedItem is RequestModel selectedRequest)
            {
                OpenEditWindow(selectedRequest);
            }
        }

        private void OpenEditWindow(RequestModel request)
        {
            // Use ActivatorUtilities to inject dependencies + passing the specific request parameter
            var editWindow = ActivatorUtilities.CreateInstance<EngineeringRequestWindow>(_serviceProvider, request);
            editWindow.ShowDialog(); // Use ShowDialog to wait for it to close
            LoadData(); // Refresh after edit
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private async void btnImport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var importer = new DesktopApp.Services.AccessImportService();
                string mdbPath = @"c:\Users\edavies\Documents\Doc Request Form\ewrfile.mdb";
                
                if (!System.IO.File.Exists(mdbPath))
                {
                    MessageBox.Show($"File not found: {mdbPath}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                btnImport.IsEnabled = false;
                btnImport.Content = "Importing...";

                int count = await importer.ImportData(mdbPath, _requestService);

                MessageBox.Show($"Successfully imported {count} records!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Import failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                btnImport.IsEnabled = true;
                btnImport.Content = "Import Access Data";
            }
        }
    }
}

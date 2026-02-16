using System;
using System.Windows;
using System.Windows.Controls;
using DesktopApp.Models;
using DesktopApp.Services;
using Microsoft.Extensions.Logging;

namespace DesktopApp
{
    public partial class EngineeringRequestWindow : Window
    {
        private readonly RequestService _requestService;
        private readonly ILogger<EngineeringRequestWindow> _logger;
        private RequestModel _currentRequest;
        private bool _isEditMode;

        public EngineeringRequestWindow(RequestService requestService, ILogger<EngineeringRequestWindow> logger) : this(requestService, null, logger)
        {
        }

        public EngineeringRequestWindow(RequestService requestService, RequestModel requestToEdit, ILogger<EngineeringRequestWindow> logger)
        {
            InitializeComponent();
            _requestService = requestService;
            _logger = logger;
            
            if (requestToEdit != null)
            {
                _currentRequest = requestToEdit;
                _isEditMode = true;
                _logger.LogInformation("EngineeringRequestWindow opened in Edit mode for ID: {Id}", requestToEdit.Id);
                LoadRequestData();
            }
            else
            {
                _currentRequest = new RequestModel();
                _isEditMode = false;
                _logger.LogInformation("EngineeringRequestWindow opened in Create mode");
                dpLogInDate.SelectedDate = DateTime.Today;
                LoadNextEwrNumber();
            }
        }

        private async void LoadNextEwrNumber()
        {
            try
            {
                string nextEwr = await _requestService.GetNextEwrNumberAsync();
                txtEwrNumber.Text = nextEwr;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating next EWR number");
                MessageBox.Show($"Error generating EWR Number: {ex.Message}");
            }
        }

        private void LoadRequestData()
        {
            txtEwrNumber.Text = _currentRequest.EwrNumber;
            txtCoNumber.Text = _currentRequest.CoNumber;
            txtDevNumber.Text = _currentRequest.DevNumber;
            txtCustomer.Text = _currentRequest.Customer;
            txtRequestedBy.Text = _currentRequest.RequestedBy;
            dpLogInDate.SelectedDate = _currentRequest.RequestDate;
            dpDateNeeded.SelectedDate = _currentRequest.DateNeeded;
            txtModel.Text = _currentRequest.ModelNumber;
            txtLine.Text = _currentRequest.LineNumber;
            txtDescription.Text = _currentRequest.RequestTitle;
            txtCharge.Text = _currentRequest.ChargeNumber;
            txtTaskDescription.Text = _currentRequest.DescriptionOfChange;
            
            btnSubmit.Content = "Update Request";
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogInformation("Back button clicked, closing EngineeringRequestWindow");
            this.Close();
        }

        private async void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _logger.LogInformation("Submit button clicked. Mode: {Mode}", _isEditMode ? "Edit" : "Create");

                _currentRequest.RequestType = "EWR";
                _currentRequest.EwrNumber = txtEwrNumber.Text;
                _currentRequest.CoNumber = txtCoNumber.Text;
                _currentRequest.DevNumber = txtDevNumber.Text;
                _currentRequest.Customer = txtCustomer.Text;
                _currentRequest.PreparedBy = txtRequestedBy.Text;
                _currentRequest.RequestedBy = txtRequestedBy.Text;
                _currentRequest.RequestDate = dpLogInDate.SelectedDate ?? DateTime.Today;
                _currentRequest.DateNeeded = dpDateNeeded.SelectedDate;
                _currentRequest.ModelNumber = txtModel.Text;
                _currentRequest.LineNumber = txtLine.Text;
                _currentRequest.RequestTitle = txtDescription.Text;
                _currentRequest.ChargeNumber = txtCharge.Text;
                _currentRequest.DescriptionOfChange = txtTaskDescription.Text;

                if (_isEditMode)
                {
                    await _requestService.UpdateRequestAsync(_currentRequest);
                    _logger.LogInformation("Successfully updated Request ID: {Id}", _currentRequest.Id);
                    MessageBox.Show($"Engineering Work Request Updated!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    int newId = await _requestService.SaveRequestAsync(_currentRequest);
                    _logger.LogInformation("Successfully saved new Request ID: {Id}", newId);
                    MessageBox.Show($"Engineering Work Request Saved!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                
                this.Close();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving request");
                MessageBox.Show($"Error saving request:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

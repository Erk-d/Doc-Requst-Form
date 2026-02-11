using System;
using System.Windows;
using System.Windows.Controls;
using DesktopApp.Models;
using DesktopApp.Services;

namespace DesktopApp
{
    public partial class EngineeringRequestWindow : Window
    {
        private readonly RequestService _requestService;
        private RequestModel _currentRequest;
        private bool _isEditMode;

        // Constructor for DI (New Request)
        public EngineeringRequestWindow(RequestService requestService) : this(requestService, null)
        {
        }

        // Constructor for Edit Mode (or Manual creation)
        public EngineeringRequestWindow(RequestService requestService, RequestModel requestToEdit)
        {
            InitializeComponent();
            _requestService = requestService;
            
            if (requestToEdit != null)
            {
                _currentRequest = requestToEdit;
                _isEditMode = true;
                LoadRequestData();
            }
            else
            {
                _currentRequest = new RequestModel();
                _isEditMode = false;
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
                 MessageBox.Show($"Error generating EWR Number: {ex.Message}");
            }
        }

        private void LoadRequestData()
        {
            // Populate fields from _currentRequest
            txtEwrNumber.Text = _currentRequest.EwrNumber;
            txtCoNumber.Text = _currentRequest.CoNumber;
            txtDevNumber.Text = _currentRequest.DevNumber;
            txtCustomer.Text = _currentRequest.Customer;
            txtRequestedBy.Text = _currentRequest.PreparedBy;
            dpLogInDate.SelectedDate = _currentRequest.RequestDate;
            dpDateNeeded.SelectedDate = _currentRequest.DateNeeded;
            txtModel.Text = _currentRequest.ModelNumber;
            txtLine.Text = _currentRequest.LineNumber;
            txtDescription.Text = _currentRequest.RequestTitle;
            txtCharge.Text = _currentRequest.ChargeNumber;
            txtTaskDescription.Text = _currentRequest.DescriptionOfChange;
            
            btnSubmit.Content = "Update Request";
        }

        private async void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Update model from UI
                _currentRequest.RequestType = "EWR";
                _currentRequest.EwrNumber = txtEwrNumber.Text;
                _currentRequest.CoNumber = txtCoNumber.Text;
                _currentRequest.DevNumber = txtDevNumber.Text;
                _currentRequest.Customer = txtCustomer.Text;
                _currentRequest.PreparedBy = txtRequestedBy.Text;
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
                    MessageBox.Show($"Engineering Work Request Updated!\nID: {_currentRequest.Id}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    int newId = await _requestService.SaveRequestAsync(_currentRequest);
                    MessageBox.Show($"Engineering Work Request Saved!\nID: {newId}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving request:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

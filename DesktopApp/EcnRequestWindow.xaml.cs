
using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using DesktopApp.Models;
using DesktopApp.Services;
using Microsoft.Extensions.Logging;

namespace DesktopApp
{
    public partial class EcnRequestWindow : Window
    {
        private string _selectedFilePath = string.Empty;
        private readonly RequestService _requestService;
        private readonly ILogger<EcnRequestWindow> _logger;
        private RequestModel _currentRequest;
        private bool _isEditMode;

        // Constructor for DI + RequestType (New Request)
        public EcnRequestWindow(RequestService requestService, ILogger<EcnRequestWindow> logger, string requestType = "ECN")
        {
            InitializeComponent();
            _requestService = requestService;
            _logger = logger;
            _currentRequest = new RequestModel { RequestType = requestType, RequestDate = DateTime.Today, RequestedBy = Environment.UserName };
            _isEditMode = false;

            ApplyTypeStyling(requestType);
            dpRequestDate.SelectedDate = DateTime.Today;
            txtPreparedBy.Text = Environment.UserName;
            // Auto-fill Request Information group
            txtRequestedBy.Text = Environment.UserName;
            dpDateOfRequest.SelectedDate = DateTime.Today;
            _logger.LogInformation("EcnRequestWindow opened for new {Type}", requestType);
        }

        // Constructor for editing existing request
        public EcnRequestWindow(RequestService requestService, ILogger<EcnRequestWindow> logger, RequestModel existingRequest)
        {
            InitializeComponent();
            _requestService = requestService;
            _logger = logger;
            _currentRequest = existingRequest;
            _isEditMode = true;

            LoadRequestData();
            ApplyTypeStyling(_currentRequest.RequestType);
            _logger.LogInformation("EcnRequestWindow opened for editing {Type} ID: {Id}", _currentRequest.RequestType, _currentRequest.Id);
        }

        private void ApplyTypeStyling(string requestType)
        {
            if (requestType == "DEV")
            {
                txtFormTitle.Text = "Engineering Deviation Request";
                lblNumberTitle.Text = "DEV No:";
                this.Title = "Engineering Deviation Form";
            }
            else
            {
                txtFormTitle.Text = "Engineering Change Notice";
                lblNumberTitle.Text = "ECN No:";
                this.Title = "Engineering Change Notice Form";
            }
        }

        private void LoadRequestData()
        {
            txtTitle.Text = _currentRequest.RequestTitle;
            txtPreparedBy.Text = _currentRequest.PreparedBy;
            dpRequestDate.SelectedDate = _currentRequest.RequestDate;
            
            txtDocAffected.Text = _currentRequest.DocumentAffected;
            txtRevision.Text = _currentRequest.Revision;
            txtDescFirstLine.Text = _currentRequest.DescriptionFirstLine;
            
            // Classifications
            SetComboByContent(cmbChangeType, _currentRequest.ChangeType);
            chkAgencyNA.IsChecked = _currentRequest.ApprovalAgencyNA;
            chkFaaMajor.IsChecked = _currentRequest.Agency_FAA_Major ?? false;
            chkFaaMinor.IsChecked = _currentRequest.Agency_FAA_Minor ?? false;
            chkQalType0.IsChecked = _currentRequest.Agency_QAL_Type0 ?? false;
            chkQalType1.IsChecked = _currentRequest.Agency_QAL_Type1 ?? false;
            chkQalType2.IsChecked = _currentRequest.Agency_QAL_Type2 ?? false;

            // Details
            txtReason.Text = _currentRequest.ReasonForChange;
            txtDescChange.Text = _currentRequest.DescriptionOfChange;
            txtJustification.Text = _currentRequest.Justification;

            // Impact Analysis
            SetImpactCheckboxes(chkArtworkYes, chkArtworkNo, _currentRequest.ImpactArtwork);
            SetImpactCheckboxes(chkCustDrawYes, chkCustDrawNo, _currentRequest.ImpactCustomerDrawing);
            SetImpactCheckboxes(chkProdCertYes, chkProdCertNo, _currentRequest.ImpactProductCert);
            SetImpactCheckboxes(chkCNCYes, chkCNCNo, _currentRequest.ImpactCNCFiles);
            SetImpactCheckboxes(chkOISYes, chkOISNo, _currentRequest.ImpactOIS);
            SetImpactCheckboxes(chkManualYes, chkManualNo, _currentRequest.ImpactProductManual);
            SetImpactCheckboxes(chkConfigYes, chkConfigNo, _currentRequest.ImpactConfigurator);
            SetImpactCheckboxes(chkMarkingYes, chkMarkingNo, _currentRequest.ImpactPartMarking);
            SetImpactCheckboxes(chkMWebsiteYes, chkMWebsiteNo, _currentRequest.ImpactWebsite);
            SetImpactCheckboxes(chkSoftwareYes, chkSoftwareNo, _currentRequest.ImpactSoftware);

            // Disposition
            SetComboByContent(cmbDispProcess, _currentRequest.DispositionInProcessType);
            txtDispProcess.Text = _currentRequest.DispositionInProcess;
            SetComboByContent(cmbDispOrder, _currentRequest.DispositionOnOrderType);
            txtDispOrder.Text = _currentRequest.DispositionOnOrder;
            SetComboByContent(cmbDispStores, _currentRequest.DispositionStoresType);
            txtDispStores.Text = _currentRequest.DispositionStores;
            SetComboByContent(cmbDispField, _currentRequest.DispositionInFieldType);
            txtDispField.Text = _currentRequest.DispositionInField;

            // Attachment
            if (!string.IsNullOrEmpty(_currentRequest.AttachmentPath))
            {
                _selectedFilePath = _currentRequest.AttachmentPath;
                lblFilePath.Text = _selectedFilePath;
            }

            btnSubmit.Content = _isEditMode ? "Update Request" : "Submit Request";

            // Request Information group
            txtRequestedBy.Text = _currentRequest.RequestedBy;
            dpDateOfRequest.SelectedDate = _currentRequest.RequestDate;
            dpNeedBy.SelectedDate = _currentRequest.DateNeeded;
            txtProject.Text = _currentRequest.Project;
            txtLaborCode.Text = _currentRequest.LaborCode;
        }

        private void SetImpactCheckboxes(CheckBox yes, CheckBox no, string? value)
        {
            yes.IsChecked = value == "Yes";
            no.IsChecked = value == "No";
        }

        private void SetComboByContent(ComboBox combo, string? value)
        {
            if (string.IsNullOrEmpty(value)) return;
            foreach (ComboBoxItem item in combo.Items)
            {
                if (item.Content?.ToString() == value)
                {
                    combo.SelectedItem = item;
                    return;
                }
            }
        }

        private void btnBrowse_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog();
            if (dlg.ShowDialog() == true)
            {
                _selectedFilePath = dlg.FileName;
                lblFilePath.Text = _selectedFilePath;
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogInformation("Back button clicked");
            this.Close();
        }

        private void chkImpact_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox chk)
            {
                string name = chk.Name;
                if (name.EndsWith("Yes"))
                {
                   var noChk = this.FindName(name.Replace("Yes", "No")) as CheckBox;
                   if (noChk != null) noChk.IsChecked = false;
                }
                else if (name.EndsWith("No"))
                {
                   var yesChk = this.FindName(name.Replace("No", "Yes")) as CheckBox;
                   if (yesChk != null) yesChk.IsChecked = false;
                }
            }
        }

        private void chkImpact_Unchecked(object sender, RoutedEventArgs e) { /* No action needed */ }

        private void chkAgencyNA_Checked(object sender, RoutedEventArgs e)
        {
            // When N/A is checked, disable and uncheck all agency classification checkboxes
            SetAgencyCheckboxesEnabled(false);
        }

        private void chkAgencyNA_Unchecked(object sender, RoutedEventArgs e)
        {
            // Re-enable agency classification checkboxes
            SetAgencyCheckboxesEnabled(true);
        }

        private void SetAgencyCheckboxesEnabled(bool enabled)
        {
            // Names must match the x:Name in EcnRequestWindow.xaml
            var checkboxes = new[] { chkFaaMajor, chkFaaMinor, chkQalType0, chkQalType1, chkQalType2 };
            foreach (var cb in checkboxes)
            {
                cb.IsEnabled = enabled;
                if (!enabled) cb.IsChecked = false;
            }
        }

        private string GetImpactValue(CheckBox yes, CheckBox no)
        {
           if (yes.IsChecked == true) return "Yes";
           if (no.IsChecked == true) return "No";
           return "Not Selected";
        }

        private async void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            lblStatus.Text = "Processing...";
            lblStatus.Foreground = System.Windows.Media.Brushes.Blue;
            btnSubmit.IsEnabled = false;

            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtPreparedBy.Text) || string.IsNullOrWhiteSpace(txtDescChange.Text))
            {
                MessageBox.Show("Please fill in required fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                lblStatus.Text = "Validation Failed";
                lblStatus.Foreground = System.Windows.Media.Brushes.Red;
                btnSubmit.IsEnabled = true;
                return;
            }

            try
            {
                _currentRequest.RequestTitle = txtTitle.Text;
                _currentRequest.PreparedBy = txtPreparedBy.Text;
                _currentRequest.RequestedBy = string.IsNullOrWhiteSpace(_currentRequest.RequestedBy) ? Environment.UserName : _currentRequest.RequestedBy;
                _currentRequest.RequestDate = dpRequestDate.SelectedDate ?? DateTime.Today;
                
                _currentRequest.DocumentAffected = txtDocAffected.Text;
                _currentRequest.Revision = txtRevision.Text;
                _currentRequest.DescriptionFirstLine = txtDescFirstLine.Text;

                // Classifications
                _currentRequest.ChangeType = (cmbChangeType.SelectedItem as ComboBoxItem)?.Content?.ToString();
                _currentRequest.ApprovalAgencyNA = chkAgencyNA.IsChecked ?? false;
                _currentRequest.Agency_FAA_Major = chkFaaMajor.IsChecked;
                _currentRequest.Agency_FAA_Minor = chkFaaMinor.IsChecked;
                _currentRequest.Agency_QAL_Type0 = chkQalType0.IsChecked;
                _currentRequest.Agency_QAL_Type1 = chkQalType1.IsChecked;
                _currentRequest.Agency_QAL_Type2 = chkQalType2.IsChecked;

                // Details
                _currentRequest.ReasonForChange = txtReason.Text;
                _currentRequest.DescriptionOfChange = txtDescChange.Text;
                _currentRequest.Justification = txtJustification.Text;

                // Impact Analysis — all 10 fields
                _currentRequest.ImpactArtwork = GetImpactValue(chkArtworkYes, chkArtworkNo);
                _currentRequest.ImpactCustomerDrawing = GetImpactValue(chkCustDrawYes, chkCustDrawNo);
                _currentRequest.ImpactProductCert = GetImpactValue(chkProdCertYes, chkProdCertNo);
                _currentRequest.ImpactCNCFiles = GetImpactValue(chkCNCYes, chkCNCNo);
                _currentRequest.ImpactOIS = GetImpactValue(chkOISYes, chkOISNo);
                _currentRequest.ImpactProductManual = GetImpactValue(chkManualYes, chkManualNo);
                _currentRequest.ImpactConfigurator = GetImpactValue(chkConfigYes, chkConfigNo);
                _currentRequest.ImpactPartMarking = GetImpactValue(chkMarkingYes, chkMarkingNo);
                _currentRequest.ImpactWebsite = GetImpactValue(chkMWebsiteYes, chkMWebsiteNo);
                _currentRequest.ImpactSoftware = GetImpactValue(chkSoftwareYes, chkSoftwareNo);

                // Disposition
                _currentRequest.DispositionInProcessType = (cmbDispProcess.SelectedItem as ComboBoxItem)?.Content?.ToString();
                _currentRequest.DispositionInProcess = txtDispProcess.Text;
                _currentRequest.DispositionOnOrderType = (cmbDispOrder.SelectedItem as ComboBoxItem)?.Content?.ToString();
                _currentRequest.DispositionOnOrder = txtDispOrder.Text;
                _currentRequest.DispositionStoresType = (cmbDispStores.SelectedItem as ComboBoxItem)?.Content?.ToString();
                _currentRequest.DispositionStores = txtDispStores.Text;
                _currentRequest.DispositionInFieldType = (cmbDispField.SelectedItem as ComboBoxItem)?.Content?.ToString();
                _currentRequest.DispositionInField = txtDispField.Text;

                // Attachment
                _currentRequest.AttachmentPath = _selectedFilePath;

                // Request Information group
                _currentRequest.RequestedBy = txtRequestedBy.Text;
                _currentRequest.DateNeeded = dpNeedBy.SelectedDate;
                _currentRequest.Project = txtProject.Text;
                _currentRequest.LaborCode = txtLaborCode.Text;

                if (_isEditMode)
                {
                    await _requestService.UpdateRequestAsync(_currentRequest);
                }
                else
                {
                    await _requestService.SaveRequestAsync(_currentRequest);
                }

                _logger.LogInformation("{Type} saved successfully", _currentRequest.RequestType);
                MessageBox.Show($"{_currentRequest.RequestType} saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving request");
                lblStatus.Text = "Error encountered.";
                lblStatus.Foreground = System.Windows.Media.Brushes.Red;
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                btnSubmit.IsEnabled = true;
            }
        }
    }
}
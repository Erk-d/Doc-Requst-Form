
using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using DesktopApp.Models;
using DesktopApp.Services;

namespace DesktopApp
{
    public partial class MainWindow : Window
    {
        private string _selectedFilePath;
        private readonly WrikeService _wrikeService;

        public MainWindow(string requestType = "ECN")
        {
            InitializeComponent();
            dpRequestDate.SelectedDate = DateTime.Today;
            _wrikeService = new WrikeService();
            
            // Pre-select the request type
            // Pre-select the request type (Default to ECN if passed, logic stored but UI Control removed)
            // requestType param kept for compatibility but not used in UI selection anymore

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

        private void chkAgencyNA_Checked(object sender, RoutedEventArgs e)
        {
            // Logic removed as txtApprovalAgency is gone
        }

        private void chkAgencyNA_Unchecked(object sender, RoutedEventArgs e)
        {
             // Logic removed as txtApprovalAgency is gone
        }

        private void chkImpact_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox chk)
            {
                // Find sibling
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

        private void chkImpact_Unchecked(object sender, RoutedEventArgs e)
        {
            // Do nothing, allowing both to be unchecked is fine (meaning "not selected")
        }

        private string GetImpactValue(CheckBox yes, CheckBox no)
        {
           if (yes.IsChecked == true) return "Yes";
           if (no.IsChecked == true) return "No";
           return "Not Selected";
        }

        private async void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            // Reset Status
            lblStatus.Text = "Processing...";
            lblStatus.Foreground = System.Windows.Media.Brushes.Blue;
            btnSubmit.IsEnabled = false;

            // 1. Validation
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || 
                string.IsNullOrWhiteSpace(txtPreparedBy.Text) || 
                string.IsNullOrWhiteSpace(txtDescChange.Text))
            {
                MessageBox.Show("Please fill in all required fields:\n- Request Title\n- Prepared By\n- Description of Change", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                lblStatus.Text = "Validation Failed";
                lblStatus.Foreground = System.Windows.Media.Brushes.Red;
                btnSubmit.IsEnabled = true;
                return;
            }

            try
            {
                // 2. Build Model
                var model = new RequestModel
                {
                    RequestTitle = txtTitle.Text,
                    PreparedBy = txtPreparedBy.Text,
                    RequestDate = dpRequestDate.SelectedDate ?? DateTime.Today,
                    RequestType = "ECN", // UI Control removed, defaulting to ECN
                    
                    // New Fields
                    ChangeType = (cmbChangeType.SelectedItem as ComboBoxItem)?.Content?.ToString(),
                    // ApprovalAgency = txtApprovalAgency.Text, // Removed from UI
                    ApprovalAgencyNA = chkAgencyNA.IsChecked == true,
                    
                    // Classifications (New)
                    Agency_FAA_Major = chkFaaMajor.IsChecked,
                    Agency_FAA_Minor = chkFaaMinor.IsChecked,
                    Agency_QAL_Type0 = chkQalType0.IsChecked,
                    Agency_QAL_Type1 = chkQalType1.IsChecked,
                    Agency_QAL_Type2 = chkQalType2.IsChecked,
                    
                    DocumentAffected = txtDocAffected.Text,
                    Revision = txtRevision.Text,
                    DescriptionFirstLine = txtDescFirstLine.Text,
                    
                    ReasonForChange = txtReason.Text,
                    DescriptionOfChange = txtDescChange.Text,
                    Justification = txtJustification.Text,

                    ImpactArtwork = GetImpactValue(chkArtworkYes, chkArtworkNo),
                    ImpactCustomerDrawing = GetImpactValue(chkCustDrawYes, chkCustDrawNo),
                    ImpactProductCert = GetImpactValue(chkProdCertYes, chkProdCertNo),
                    ImpactCNCFiles = GetImpactValue(chkCNCYes, chkCNCNo),
                    ImpactOIS = GetImpactValue(chkOISYes, chkOISNo),
                    ImpactProductManual = GetImpactValue(chkManualYes, chkManualNo),
                    ImpactConfigurator = GetImpactValue(chkConfigYes, chkConfigNo),
                    ImpactPartMarking = GetImpactValue(chkMarkingYes, chkMarkingNo),
                    ImpactWebsite = GetImpactValue(chkMWebsiteYes, chkMWebsiteNo),
                    ImpactSoftware = GetImpactValue(chkSoftwareYes, chkSoftwareNo),
                    
                    DispositionInProcess = txtDispProcess.Text,
                    DispositionInProcessType = (cmbDispProcess.SelectedItem as ComboBoxItem)?.Content?.ToString(),
                    
                    DispositionOnOrder = txtDispOrder.Text,
                    DispositionOnOrderType = (cmbDispOrder.SelectedItem as ComboBoxItem)?.Content?.ToString(),
                    
                    DispositionStores = txtDispStores.Text,
                    DispositionStoresType = (cmbDispStores.SelectedItem as ComboBoxItem)?.Content?.ToString(),
                    
                    DispositionInField = txtDispField.Text,
                    DispositionInFieldType = (cmbDispField.SelectedItem as ComboBoxItem)?.Content?.ToString(),
                    
                    AttachmentPath = _selectedFilePath
                };

                // 3. Submit
                var taskId = await _wrikeService.CreateTaskAsync(model);
                
                // 4. Upload Attachment
                if (!string.IsNullOrEmpty(_selectedFilePath))
                {
                     lblStatus.Text = $"Task Created ({taskId}). Uploading Attachment...";
                     await _wrikeService.UploadAttachmentAsync(taskId, _selectedFilePath);
                }

                lblStatus.Text = $"Success! Task ID: {taskId}";
                lblStatus.Foreground = System.Windows.Media.Brushes.Green;
                MessageBox.Show($"Request successfully created in 'Engineering Requests (Private)'!\nTask ID: {taskId}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                
                // Optional: Clear form here?
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Error encountered.";
                lblStatus.Foreground = System.Windows.Media.Brushes.Red;
                MessageBox.Show($"Error submitting request:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                btnSubmit.IsEnabled = true;
            }
        }
    }
}
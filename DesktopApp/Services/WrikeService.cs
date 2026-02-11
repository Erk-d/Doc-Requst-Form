
using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using DesktopApp.Models;

namespace DesktopApp.Services
{
    public class WrikeService
    {
        private readonly HttpClient _httpClient;
        private string _bearerToken;
        private string _folderId;
        private string _customFieldId;

        public WrikeService()
        {
            _httpClient = new HttpClient();
            LoadConfiguration();
        }

        private void LoadConfiguration()
        {
            try
            {
                var text = File.ReadAllText("appsettings.json");
                using var doc = JsonDocument.Parse(text);
                var settings = doc.RootElement.GetProperty("WrikeSettings");
                
                _bearerToken = settings.GetProperty("BearerToken").GetString();
                _folderId = settings.GetProperty("FolderId").GetString();
                _customFieldId = settings.GetProperty("RequestTypeCustomFieldId").GetString(); // We might not use this if we stripped it, but keeping for config completeness

                if (!string.IsNullOrEmpty(_bearerToken))
                {
                    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _bearerToken);
                }
            }
            catch (Exception ex)
            {
                // In a real app we might log this or throw
                System.Diagnostics.Debug.WriteLine($"Error loading config: {ex.Message}");
            }
        }

        public async Task<string> CreateTaskAsync(RequestModel model)
        {
            var description = FormatTaskDescription(model);

            var taskData = new
            {
                title = model.RequestTitle,
                description = description
                // We removed customFields based on web app transition
            };
            
            var jsonContent = JsonSerializer.Serialize(taskData);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"https://www.wrike.com/api/v4/folders/{_folderId}/tasks", content);
            
            var responseBody = await response.Content.ReadAsStringAsync();
            
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to create task: {response.StatusCode} - {responseBody}");
            }

            using var doc = JsonDocument.Parse(responseBody);
            // Response format: { "kind": "tasks", "data": [ { "id": "..." } ] }
            var taskId = doc.RootElement.GetProperty("data")[0].GetProperty("id").GetString();
            return taskId;
        }

        public async Task UploadAttachmentAsync(string taskId, string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath)) return;

            using var content = new MultipartFormDataContent();
            using var stream = File.OpenRead(filePath);
            using var fileContent = new StreamContent(stream);
            
            // Try to guess mime type or default
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            content.Add(fileContent, "resource", Path.GetFileName(filePath));

            var response = await _httpClient.PostAsync($"https://www.wrike.com/api/v4/tasks/{taskId}/attachments", content);

            if (!response.IsSuccessStatusCode)
            {
                 var error = await response.Content.ReadAsStringAsync();
                 throw new Exception($"Failed to upload attachment: {response.StatusCode} - {error}");
            }
        }

        private string FormatTaskDescription(RequestModel model)
        {
            var sb = new StringBuilder();
            sb.Append("<h1>Engineering Request Details</h1>");
            sb.Append($"<p><b>Prepared By:</b> {model.PreparedBy}</p>");
            sb.Append($"<p><b>Date:</b> {model.RequestDate:yyyy-MM-dd}</p>");
            
            sb.Append("<h2>ECN Specifics</h2>");
            sb.Append("<ul>");
            sb.Append($"<li><b>Document Affected:</b> {model.DocumentAffected}</li>");
            sb.Append($"<li><b>Revision:</b> {model.Revision}</li>");
            sb.Append($"<li><b>Description (First Line):</b> {model.DescriptionFirstLine}</li>");
            sb.Append("</ul>");

            sb.Append("<h2>Classifications</h2>");
            sb.Append("<ul>");
            sb.Append($"<li><b>Type of Change:</b> {model.ChangeType}</li>");
            
            var agency = model.ApprovalAgencyNA ? "N/A" : "Not Selected";
            sb.Append($"<li><b>Approval Agency:</b> {agency}</li>");
            
            sb.Append("<li><b>FAA/PMA:</b>");
            if (model.Agency_FAA_Major == true) sb.Append(" Major");
            if (model.Agency_FAA_Minor == true) sb.Append(" Minor");
            sb.Append("</li>");

            sb.Append("<li><b>QAL-1:</b>");
            if (model.Agency_QAL_Type0 == true) sb.Append(" Type 0");
            if (model.Agency_QAL_Type1 == true) sb.Append(" Type 1");
            if (model.Agency_QAL_Type2 == true) sb.Append(" Type 2");
            sb.Append("</li>");
            sb.Append("</ul>");

            sb.Append("<h2>Details</h2>");
            sb.Append($"<p><b>Reason for Change:</b><br/>{model.ReasonForChange?.Replace("\n", "<br/>")}</p>");
            sb.Append($"<p><b>Description of Change:</b><br/>{model.DescriptionOfChange?.Replace("\n", "<br/>")}</p>");
            sb.Append($"<p><b>Justification:</b><br/>{model.Justification?.Replace("\n", "<br/>")}</p>");

            sb.Append("<h2>Impact Analysis</h2>");
            sb.Append("<ul>");
            sb.Append($"<li><b>Artwork:</b> {model.ImpactArtwork}</li>");
            sb.Append($"<li><b>Customer Drawing:</b> {model.ImpactCustomerDrawing}</li>");
            sb.Append($"<li><b>Product Certification:</b> {model.ImpactProductCert}</li>");
            sb.Append($"<li><b>CNC Files:</b> {model.ImpactCNCFiles}</li>");
            sb.Append($"<li><b>OIS:</b> {model.ImpactOIS}</li>");
            sb.Append($"<li><b>Product Manual:</b> {model.ImpactProductManual}</li>");
            sb.Append($"<li><b>Configurator:</b> {model.ImpactConfigurator}</li>");
            sb.Append($"<li><b>Part Marking:</b> {model.ImpactPartMarking}</li>");
            sb.Append($"<li><b>Website:</b> {model.ImpactWebsite}</li>");
            sb.Append($"<li><b>Associated Software:</b> {model.ImpactSoftware}</li>");
            sb.Append("</ul>");

            sb.Append("<h2>Disposition</h2>");
            sb.Append($"<p><b>In Process:</b> {model.DispositionInProcessType} - {model.DispositionInProcess}</p>");
            sb.Append($"<p><b>On Order:</b> {model.DispositionOnOrderType} - {model.DispositionOnOrder}</p>");
            sb.Append($"<p><b>Stores:</b> {model.DispositionStoresType} - {model.DispositionStores}</p>");
            sb.Append($"<p><b>In Field:</b> {model.DispositionInFieldType} - {model.DispositionInField}</p>");

            return sb.ToString();
        }
    }
}

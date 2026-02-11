using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Doc_Request_Form.Pages;

namespace Doc_Request_Form.Services;

public class WrikeService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public WrikeService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;

        var token = _configuration["WrikeSettings:BearerToken"];
        if (!string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    public async Task<string> CreateTaskAsync(IndexModel model)
    {
        var folderId = _configuration["WrikeSettings:FolderId"];
        var customFieldId = _configuration["WrikeSettings:RequestTypeCustomFieldId"];

        var description = FormatTaskDescription(model);

        var taskData = new
        {
            title = model.RequestTitle,
            description = description
        };
        
        // Wrike API expects form-url-encoded or JSON. JSON is preferred if supported, but key documentation often points to form fields.
        // However, "customFields" often requires a JSON array stringified if sending as form-data, or raw JSON body.
        // Let's try standard JSON body which is modern Wrike API v4 standard.
        
        var jsonContent = JsonSerializer.Serialize(taskData);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

        Console.WriteLine($"[DEBUG] Sending Request to: https://www.wrike.com/api/v4/folders/{folderId}/tasks");
        Console.WriteLine($"[DEBUG] Payload: {jsonContent}");

        var response = await _httpClient.PostAsync($"https://www.wrike.com/api/v4/folders/{folderId}/tasks", content);
        
        var responseBody = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"[DEBUG] Response Code: {response.StatusCode}");
        Console.WriteLine($"[DEBUG] Response Body: {responseBody}");

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception($"Failed to create task: {response.StatusCode} - {responseBody}");
        }

        using var doc = JsonDocument.Parse(responseBody);
        // Response format: { "kind": "tasks", "data": [ { "id": "..." } ] }
        var taskId = doc.RootElement.GetProperty("data")[0].GetProperty("id").GetString();
        return taskId;
    }

    public async Task UploadAttachmentAsync(string taskId, IFormFile file)
    {
        if (file == null || file.Length == 0) return;

        using var content = new MultipartFormDataContent();
        using var stream = file.OpenReadStream();
        using var fileContent = new StreamContent(stream);
        
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
        content.Add(fileContent, "resource", file.FileName);

        var response = await _httpClient.PostAsync($"https://www.wrike.com/api/v4/tasks/{taskId}/attachments", content);

        if (!response.IsSuccessStatusCode)
        {
             var error = await response.Content.ReadAsStringAsync();
             throw new Exception($"Failed to upload attachment: {response.StatusCode} - {error}");
        }
    }

    private string FormatTaskDescription(IndexModel model)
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
        sb.Append($"<li><b>Type of Change:</b> {model.RequestType}</li>");
        sb.Append($"<li><b>Agency Classification:</b> {model.AgencyClassification}</li>");
        sb.Append("</ul>");

        sb.Append("<h2>Details</h2>");
        sb.Append($"<p><b>Reason for Change:</b><br/>{model.ReasonForChange?.Replace("\n", "<br/>")}</p>");
        sb.Append($"<p><b>Description of Change:</b><br/>{model.DescriptionOfChange?.Replace("\n", "<br/>")}</p>");
        sb.Append($"<p><b>Justification:</b><br/>{model.Justification?.Replace("\n", "<br/>")}</p>");

        sb.Append("<h2>Impact Analysis</h2>");
        sb.Append("<ul>");
        if (model.ImpactArtwork) sb.Append("<li>Artwork</li>");
        if (model.ImpactCustomerDrawing) sb.Append("<li>Customer Drawing</li>");
        if (model.ImpactProductCert) sb.Append("<li>Product Certification</li>");
        if (model.ImpactCNCFiles) sb.Append("<li>CNC Files</li>");
        if (model.ImpactOIS) sb.Append("<li>OIS</li>");
        if (model.ImpactProductManual) sb.Append("<li>Product Manual</li>");
        if (model.ImpactConfigurator) sb.Append("<li>Configurator</li>");
        if (model.ImpactPartMarking) sb.Append("<li>Part Marking</li>");
        if (model.ImpactWebsite) sb.Append("<li>Website</li>");
        if (model.ImpactSoftware) sb.Append("<li>Associated Software</li>");
        sb.Append("</ul>");

        sb.Append("<h2>Disposition</h2>");
        sb.Append($"<p><b>In Process:</b> {model.DispositionInProcess}</p>");
        sb.Append($"<p><b>On Order:</b> {model.DispositionOnOrder}</p>");
        sb.Append($"<p><b>Stores:</b> {model.DispositionStores}</p>");
        sb.Append($"<p><b>In Field:</b> {model.DispositionInField}</p>");

        return sb.ToString();
    }
}

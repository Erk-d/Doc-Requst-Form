using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Doc_Request_Form.Pages;

public class IndexModel : PageModel
{
    [BindProperty]
    public string? DocumentAffected { get; set; }

    [BindProperty]
    public string? Revision { get; set; }

    [BindProperty]
    public string? DescriptionFirstLine { get; set; }

    [BindProperty]
    public string RequestType { get; set; } // Required

    [BindProperty]
    public string? AgencyClassification { get; set; }

    [BindProperty]
    public string? ReasonForChange { get; set; }

    [BindProperty]
    public string RequestTitle { get; set; } // Required

    [BindProperty]
    public string PreparedBy { get; set; } // Required

    [BindProperty]
    public DateTime RequestDate { get; set; } = DateTime.Today;

    [BindProperty]
    public string DescriptionOfChange { get; set; } // Required

    [BindProperty]
    public string? Justification { get; set; }

    // Impacts
    [BindProperty] public bool ImpactArtwork { get; set; }
    [BindProperty] public bool ImpactCustomerDrawing { get; set; }
    [BindProperty] public bool ImpactProductCert { get; set; }
    [BindProperty] public bool ImpactCNCFiles { get; set; }
    [BindProperty] public bool ImpactOIS { get; set; }
    [BindProperty] public bool ImpactProductManual { get; set; }
    [BindProperty] public bool ImpactConfigurator { get; set; }
    [BindProperty] public bool ImpactPartMarking { get; set; }
    [BindProperty] public bool ImpactWebsite { get; set; }
    [BindProperty] public bool ImpactSoftware { get; set; }

    // Disposition
    [BindProperty] public string? DispositionInProcess { get; set; }
    [BindProperty] public string? DispositionOnOrder { get; set; }
    [BindProperty] public string? DispositionStores { get; set; }
    [BindProperty] public string? DispositionInField { get; set; }

    [BindProperty]
    public IFormFile? RedlineAttachment { get; set; }

    public string Message { get; set; }

    private readonly Doc_Request_Form.Services.WrikeService _wrikeService;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(Doc_Request_Form.Services.WrikeService wrikeService, ILogger<IndexModel> logger)
    {
        _wrikeService = wrikeService;
        _logger = logger;
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            foreach (var state in ModelState)
            {
                if (state.Value.Errors.Count > 0)
                {
                   Console.WriteLine($"[VALIDATION ERROR] Key: {state.Key}, Error: {state.Value.Errors[0].ErrorMessage}");
                }
            }
            Message = "Validation Failed! Please check headers.";
            return Page();
        }

        try
        {
            var taskId = await _wrikeService.CreateTaskAsync(this);
            
            if (RedlineAttachment != null)
            {
                try 
                {
                    await _wrikeService.UploadAttachmentAsync(taskId, RedlineAttachment);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to upload attachment");
                    Message = $"Request created (ID: {taskId}) but attachment upload failed. Please contact engineering.";
                    return Page();
                }
            }

            Message = $"Success! Request created. Wrike Task ID: {taskId}";
            // Optionally reset form
            ModelState.Clear();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create Wrike task");
            Message = $"Error creating request: {ex.Message}";
        }

        return Page();
    }
}

using System;

namespace DesktopApp.Models
{
    public class EwrRequest
    {
        public int Id { get; set; }
        public string? EwrNumber { get; set; }
        public string RequestTitle { get; set; } = string.Empty;
        public string PreparedBy { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; } = DateTime.Today;
        public string RequestType { get; set; } = "EWR";
        public string RequestedBy { get; set; } = string.Empty;

        public string? DescriptionOfChange { get; set; }
        public string? AdditionalTaskNotes { get; set; }
        public bool IsAeroOemGroup { get; set; }
        public string? AssignedTo { get; set; }
        public bool CopyToOriginator { get; set; }
        public DateTime? DateCompleted { get; set; }
        public bool IsComplete { get; set; }
        public string? Project { get; set; }
        public DateTime? ShipDate { get; set; }
        public bool IsSpecialsGroup { get; set; }
        public bool IsStandardsGroup { get; set; }
        public string? StatusNotes { get; set; }

        public string? CoNumber { get; set; }
        public string? DevNumber { get; set; }
        public string? Customer { get; set; }
        public DateTime? DateNeeded { get; set; }
        public string? ModelNumber { get; set; }
        public string? LineNumber { get; set; }
        public string? ChargeNumber { get; set; }
        
        public string? AttachmentPath { get; set; }
    }
}

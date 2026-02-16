using System;

namespace DesktopApp.Models
{
    /// <summary>
    /// Shared base class for ECN and DEV requests, containing all common fields:
    /// classifications, impact analysis, disposition, and agency approvals.
    /// This eliminates ~40 duplicated properties between EcnRequest and DevRequest.
    /// </summary>
    public abstract class ChangeNoticeBase
    {
        public int Id { get; set; }
        public string RequestTitle { get; set; } = string.Empty;
        public string PreparedBy { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; } = DateTime.Today;
        public string RequestedBy { get; set; } = string.Empty;

        public string? DocumentAffected { get; set; }
        public string? Revision { get; set; }
        public string? DescriptionFirstLine { get; set; }

        // Classifications
        public string? ChangeType { get; set; }
        public bool ApprovalAgencyNA { get; set; }
        public bool? Agency_FAA_Major { get; set; }
        public bool? Agency_FAA_Minor { get; set; }
        public bool? Agency_QAL_Type0 { get; set; }
        public bool? Agency_QAL_Type1 { get; set; }
        public bool? Agency_QAL_Type2 { get; set; }

        // Details
        public string? ReasonForChange { get; set; }
        public string? DescriptionOfChange { get; set; }
        public string? Justification { get; set; }

        // Impact Analysis
        public string? ImpactArtwork { get; set; }
        public string? ImpactCustomerDrawing { get; set; }
        public string? ImpactProductCert { get; set; }
        public string? ImpactCNCFiles { get; set; }
        public string? ImpactOIS { get; set; }
        public string? ImpactProductManual { get; set; }
        public string? ImpactConfigurator { get; set; }
        public string? ImpactPartMarking { get; set; }
        public string? ImpactWebsite { get; set; }
        public string? ImpactSoftware { get; set; }

        // Disposition
        public string? DispositionInProcess { get; set; }
        public string? DispositionInProcessType { get; set; }
        public string? DispositionOnOrder { get; set; }
        public string? DispositionOnOrderType { get; set; }
        public string? DispositionStores { get; set; }
        public string? DispositionStoresType { get; set; }
        public string? DispositionInField { get; set; }
        public string? DispositionInFieldType { get; set; }

        public string? AttachmentPath { get; set; }

        // Request Info (bottom section)
        public DateTime? DateNeeded { get; set; }
        public string? Project { get; set; }
        public string? LaborCode { get; set; }
    }
}

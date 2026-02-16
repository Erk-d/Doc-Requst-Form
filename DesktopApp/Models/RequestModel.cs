
using System;

namespace DesktopApp.Models
{
    public class RequestModel
    {
        public int Id { get; set; }
        public string RequestTitle { get; set; } = string.Empty;
        public string PreparedBy { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; } = DateTime.Today;

        public string? DocumentAffected { get; set; }
        public string? Revision { get; set; }
        public string? DescriptionFirstLine { get; set; }

        public string RequestType { get; set; } = string.Empty; // E.g., ECN, EWR, DEV
        public string RequestedBy { get; set; } = string.Empty; // Auto-populated with Windows username
        
        // Engineering Work Request Fields
        public string? EwrNumber { get; set; }
        public string? DescriptionOfChange { get; set; } // Task Description

        // New Fields from Access Database (ewrfile.mdb)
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

        // ECN Specific Fields
        public string? EcnNumber { get; set; }
        public string? Customer { get; set; }
        public DateTime? DateNeeded { get; set; }
        public string? ModelNumber { get; set; }
        public string? LineNumber { get; set; }
        public string? ChargeNumber { get; set; }
        
        public string? DevNumber { get; set; } // Deviation Number
        public string? CoNumber { get; set; }
        
        // New Fields per Redline 02
        public string? ChangeType { get; set; } // Minor / Major
        public string? ApprovalAgency { get; set; }
        public bool ApprovalAgencyNA { get; set; }

        // Classifications
        public bool? Agency_FAA_Major { get; set; }
        public bool? Agency_FAA_Minor { get; set; }
        public bool? Agency_QAL_Type0 { get; set; }
        public bool? Agency_QAL_Type1 { get; set; }
        public bool? Agency_QAL_Type2 { get; set; }
        public string? ReasonForChange { get; set; }
        public string? Justification { get; set; }

        // Impacts (Yes/No/Null)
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

        // Attachment Path
        public string? AttachmentPath { get; set; }

        // Additional Request Info
        public string? LaborCode { get; set; }

        public string? RequestNumberDisplay => RequestType == "EWR" ? EwrNumber : 
                                              RequestType == "ECN" ? EcnNumber : 
                                              RequestType == "DEV" ? DevNumber : "";
    }
}

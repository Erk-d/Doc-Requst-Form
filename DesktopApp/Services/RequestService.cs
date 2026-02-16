using DesktopApp.Data;
using DesktopApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DesktopApp.Services
{
    public class RequestService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<RequestService> _logger;

        public RequestService(AppDbContext context, ILogger<RequestService> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Retry wrapper for SaveChangesAsync to handle SQLite busy/locked errors
        /// when multiple users access the shared network database.
        /// </summary>
        private async Task SaveChangesWithRetryAsync(int maxRetries = 3, int delayMs = 500)
        {
            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    await _context.SaveChangesAsync();
                    return;
                }
                catch (Microsoft.Data.Sqlite.SqliteException ex) when (ex.SqliteErrorCode == 5 && attempt < maxRetries) // SQLITE_BUSY
                {
                    _logger.LogWarning("Database busy (attempt {Attempt}/{Max}), retrying in {Delay}ms...", attempt, maxRetries, delayMs);
                    await Task.Delay(delayMs * attempt); // Increasing backoff
                }
            }
        }

        public async Task<int> SaveRequestAsync(RequestModel model)
        {
            _logger.LogInformation("Saving new {Type} request", model.RequestType);
            
            if (model.RequestType == "EWR")
            {
                var request = MapToEwr(model);
                _context.EwrRequests.Add(request);
                await SaveChangesWithRetryAsync();
                return request.Id;
            }
            else if (model.RequestType == "ECN")
            {
                var request = MapToEcn(model);
                _context.EcnRequests.Add(request);
                await SaveChangesWithRetryAsync();
                return request.Id;
            }
            else if (model.RequestType == "DEV")
            {
                var request = MapToDev(model);
                _context.DevRequests.Add(request);
                await SaveChangesWithRetryAsync();
                return request.Id;
            }
            throw new ArgumentException($"Unknown request type: {model.RequestType}");
        }

        /// <summary>
        /// Batch-imports EWR records with duplicate detection by EwrNumber.
        /// Uses a single SaveChangesAsync call instead of one per record.
        /// Returns (importedCount, skippedCount).
        /// </summary>
        public async Task<(int Imported, int Skipped)> BatchSaveEwrRequestsAsync(IReadOnlyList<RequestModel> models)
        {
            _logger.LogInformation("Batch saving {Count} EWR records with duplicate detection", models.Count);

            // Load all existing EWR numbers for duplicate check
            var existingNumbers = new HashSet<string>(
                await _context.EwrRequests
                    .Where(r => !string.IsNullOrEmpty(r.EwrNumber))
                    .Select(r => r.EwrNumber!)
                    .ToListAsync(),
                StringComparer.OrdinalIgnoreCase
            );

            int imported = 0;
            int skipped = 0;

            foreach (var model in models)
            {
                // Skip duplicates by EWR number
                if (!string.IsNullOrWhiteSpace(model.EwrNumber) && existingNumbers.Contains(model.EwrNumber))
                {
                    skipped++;
                    continue;
                }

                var entity = MapToEwr(model);
                _context.EwrRequests.Add(entity);
                imported++;

                // Track the newly added number to catch duplicates within the batch itself
                if (!string.IsNullOrWhiteSpace(model.EwrNumber))
                    existingNumbers.Add(model.EwrNumber);
            }

            if (imported > 0)
                await SaveChangesWithRetryAsync();

            _logger.LogInformation("Batch import complete: {Imported} imported, {Skipped} duplicates skipped", imported, skipped);
            return (imported, skipped);
        }

        public async Task UpdateRequestAsync(RequestModel model)
        {
            _logger.LogInformation("Updating {Type} request ID {Id}", model.RequestType, model.Id);
            
            if (model.RequestType == "EWR")
            {
                var existing = await _context.EwrRequests.FindAsync(model.Id);
                if (existing == null)
                {
                    _logger.LogWarning("EWR request ID {Id} not found for update", model.Id);
                    throw new KeyNotFoundException($"EWR request with ID {model.Id} was not found.");
                }
                UpdateEwrFromModel(existing, model);
                await SaveChangesWithRetryAsync();
            }
            else if (model.RequestType == "ECN")
            {
                var existing = await _context.EcnRequests.FindAsync(model.Id);
                if (existing == null)
                {
                    _logger.LogWarning("ECN request ID {Id} not found for update", model.Id);
                    throw new KeyNotFoundException($"ECN request with ID {model.Id} was not found.");
                }
                UpdateEcnFromModel(existing, model);
                await SaveChangesWithRetryAsync();
            }
            else if (model.RequestType == "DEV")
            {
                var existing = await _context.DevRequests.FindAsync(model.Id);
                if (existing == null)
                {
                    _logger.LogWarning("DEV request ID {Id} not found for update", model.Id);
                    throw new KeyNotFoundException($"DEV request with ID {model.Id} was not found.");
                }
                UpdateDevFromModel(existing, model);
                await SaveChangesWithRetryAsync();
            }
        }

        public async Task<List<RequestModel>> GetAllRequestsAsync()
        {
            _logger.LogDebug("Fetching all requests from separate tables");
            
            var ewrData = await _context.EwrRequests.ToListAsync();
            var ecnData = await _context.EcnRequests.ToListAsync();
            var devData = await _context.DevRequests.ToListAsync();

            var combined = new List<RequestModel>();
            combined.AddRange(ewrData.Select(MapFromEwr));
            combined.AddRange(ecnData.Select(MapFromEcn));
            combined.AddRange(devData.Select(MapFromDev));

            return combined.OrderByDescending(r => r.RequestDate).ToList();
        }

        public async Task<string> GetNextEwrNumberAsync()
        {
            // 5490 = last EWR number from the legacy Access database (ewrfile.mdb).
            // This ensures new numbers always start after the legacy data even if the DB is empty.
            const int legacyLastEwrNumber = 5490;

            var allNumbers = await _context.EwrRequests
                .Where(r => !string.IsNullOrEmpty(r.EwrNumber))
                .Select(r => r.EwrNumber)
                .ToListAsync();

            int maxEwr = legacyLastEwrNumber;
            foreach (var numStr in allNumbers)
            {
                if (int.TryParse(numStr, out int num) && num > maxEwr) maxEwr = num;
            }

            return (maxEwr + 1).ToString();
        }

        // --- Helper Mappings ---

        private EwrRequest MapToEwr(RequestModel m) => new EwrRequest {
            EwrNumber = m.EwrNumber, RequestTitle = m.RequestTitle, PreparedBy = m.PreparedBy, RequestDate = m.RequestDate,
            RequestedBy = m.RequestedBy,
            DescriptionOfChange = m.DescriptionOfChange, AdditionalTaskNotes = m.AdditionalTaskNotes,
            IsAeroOemGroup = m.IsAeroOemGroup, AssignedTo = m.AssignedTo, CopyToOriginator = m.CopyToOriginator,
            DateCompleted = m.DateCompleted, IsComplete = m.IsComplete, Project = m.Project, ShipDate = m.ShipDate,
            IsSpecialsGroup = m.IsSpecialsGroup, IsStandardsGroup = m.IsStandardsGroup, StatusNotes = m.StatusNotes,
            CoNumber = m.CoNumber, DevNumber = m.DevNumber, Customer = m.Customer, DateNeeded = m.DateNeeded,
            ModelNumber = m.ModelNumber, LineNumber = m.LineNumber, ChargeNumber = m.ChargeNumber, AttachmentPath = m.AttachmentPath
        };

        private void UpdateEwrFromModel(EwrRequest target, RequestModel m) {
            target.EwrNumber = m.EwrNumber; target.RequestTitle = m.RequestTitle; target.PreparedBy = m.PreparedBy;
            target.RequestedBy = m.RequestedBy;
            target.RequestDate = m.RequestDate; target.DescriptionOfChange = m.DescriptionOfChange;
            target.Project = m.Project; target.IsComplete = m.IsComplete; 
            target.AssignedTo = m.AssignedTo; target.DateCompleted = m.DateCompleted;
            target.AdditionalTaskNotes = m.AdditionalTaskNotes; target.StatusNotes = m.StatusNotes;
            target.IsAeroOemGroup = m.IsAeroOemGroup; target.CopyToOriginator = m.CopyToOriginator;
            target.ShipDate = m.ShipDate; target.IsSpecialsGroup = m.IsSpecialsGroup;
            target.IsStandardsGroup = m.IsStandardsGroup; target.Customer = m.Customer;
            target.DateNeeded = m.DateNeeded; target.CoNumber = m.CoNumber; target.DevNumber = m.DevNumber;
            target.ModelNumber = m.ModelNumber; target.LineNumber = m.LineNumber;
            target.ChargeNumber = m.ChargeNumber; target.AttachmentPath = m.AttachmentPath;
        }

        private EcnRequest MapToEcn(RequestModel m) => new EcnRequest {
            EcnNumber = m.EcnNumber, RequestTitle = m.RequestTitle, PreparedBy = m.PreparedBy, RequestDate = m.RequestDate,
            RequestedBy = m.RequestedBy,
            DocumentAffected = m.DocumentAffected, Revision = m.Revision, DescriptionFirstLine = m.DescriptionFirstLine,
            ChangeType = m.ChangeType, ApprovalAgencyNA = m.ApprovalAgencyNA, ReasonForChange = m.ReasonForChange,
            DescriptionOfChange = m.DescriptionOfChange, Justification = m.Justification, AttachmentPath = m.AttachmentPath,
            ImpactArtwork = m.ImpactArtwork, ImpactCustomerDrawing = m.ImpactCustomerDrawing, ImpactProductCert = m.ImpactProductCert,
            ImpactCNCFiles = m.ImpactCNCFiles, ImpactOIS = m.ImpactOIS, ImpactProductManual = m.ImpactProductManual,
            ImpactConfigurator = m.ImpactConfigurator, ImpactPartMarking = m.ImpactPartMarking, ImpactWebsite = m.ImpactWebsite,
            ImpactSoftware = m.ImpactSoftware,
            DispositionInProcess = m.DispositionInProcess, DispositionInProcessType = m.DispositionInProcessType,
            DispositionOnOrder = m.DispositionOnOrder, DispositionOnOrderType = m.DispositionOnOrderType,
            DispositionStores = m.DispositionStores, DispositionStoresType = m.DispositionStoresType,
            DispositionInField = m.DispositionInField, DispositionInFieldType = m.DispositionInFieldType,
            Agency_FAA_Major = m.Agency_FAA_Major, Agency_FAA_Minor = m.Agency_FAA_Minor,
            Agency_QAL_Type0 = m.Agency_QAL_Type0, Agency_QAL_Type1 = m.Agency_QAL_Type1, Agency_QAL_Type2 = m.Agency_QAL_Type2,
            DateNeeded = m.DateNeeded, Project = m.Project, LaborCode = m.LaborCode
        };

        private void UpdateEcnFromModel(EcnRequest target, RequestModel m) {
            target.EcnNumber = m.EcnNumber; target.RequestTitle = m.RequestTitle; target.PreparedBy = m.PreparedBy;
            target.RequestedBy = m.RequestedBy;
            target.RequestDate = m.RequestDate; target.DescriptionOfChange = m.DescriptionOfChange;
            target.DocumentAffected = m.DocumentAffected; target.Revision = m.Revision;
            target.DescriptionFirstLine = m.DescriptionFirstLine; target.ChangeType = m.ChangeType;
            target.ApprovalAgencyNA = m.ApprovalAgencyNA;
            target.ReasonForChange = m.ReasonForChange; target.Justification = m.Justification;
            target.AttachmentPath = m.AttachmentPath;
            // Impact fields (previously truncated — all 10 fields now mapped)
            target.ImpactArtwork = m.ImpactArtwork; target.ImpactCustomerDrawing = m.ImpactCustomerDrawing;
            target.ImpactProductCert = m.ImpactProductCert; target.ImpactCNCFiles = m.ImpactCNCFiles;
            target.ImpactOIS = m.ImpactOIS; target.ImpactProductManual = m.ImpactProductManual;
            target.ImpactConfigurator = m.ImpactConfigurator; target.ImpactPartMarking = m.ImpactPartMarking;
            target.ImpactWebsite = m.ImpactWebsite; target.ImpactSoftware = m.ImpactSoftware;
            // Agency classification fields
            target.Agency_FAA_Major = m.Agency_FAA_Major; target.Agency_FAA_Minor = m.Agency_FAA_Minor;
            target.Agency_QAL_Type0 = m.Agency_QAL_Type0; target.Agency_QAL_Type1 = m.Agency_QAL_Type1;
            target.Agency_QAL_Type2 = m.Agency_QAL_Type2;
            // Disposition fields
            target.DispositionInProcess = m.DispositionInProcess; target.DispositionInProcessType = m.DispositionInProcessType;
            target.DispositionOnOrder = m.DispositionOnOrder; target.DispositionOnOrderType = m.DispositionOnOrderType;
            target.DispositionStores = m.DispositionStores; target.DispositionStoresType = m.DispositionStoresType;
            target.DispositionInField = m.DispositionInField; target.DispositionInFieldType = m.DispositionInFieldType;
            // Request Info fields
            target.DateNeeded = m.DateNeeded; target.Project = m.Project; target.LaborCode = m.LaborCode;
        }

        private DevRequest MapToDev(RequestModel m) => new DevRequest {
            DevNumber = m.DevNumber, RequestTitle = m.RequestTitle, PreparedBy = m.PreparedBy, RequestDate = m.RequestDate,
            RequestedBy = m.RequestedBy,
            DocumentAffected = m.DocumentAffected, Revision = m.Revision, DescriptionFirstLine = m.DescriptionFirstLine,
            ChangeType = m.ChangeType, ApprovalAgencyNA = m.ApprovalAgencyNA, ReasonForChange = m.ReasonForChange,
            DescriptionOfChange = m.DescriptionOfChange, Justification = m.Justification, AttachmentPath = m.AttachmentPath,
            ImpactArtwork = m.ImpactArtwork, ImpactCustomerDrawing = m.ImpactCustomerDrawing, ImpactProductCert = m.ImpactProductCert,
            ImpactCNCFiles = m.ImpactCNCFiles, ImpactOIS = m.ImpactOIS, ImpactProductManual = m.ImpactProductManual,
            ImpactConfigurator = m.ImpactConfigurator, ImpactPartMarking = m.ImpactPartMarking, ImpactWebsite = m.ImpactWebsite,
            ImpactSoftware = m.ImpactSoftware,
            DispositionInProcess = m.DispositionInProcess, DispositionInProcessType = m.DispositionInProcessType,
            DispositionOnOrder = m.DispositionOnOrder, DispositionOnOrderType = m.DispositionOnOrderType,
            DispositionStores = m.DispositionStores, DispositionStoresType = m.DispositionStoresType,
            DispositionInField = m.DispositionInField, DispositionInFieldType = m.DispositionInFieldType,
            Agency_FAA_Major = m.Agency_FAA_Major, Agency_FAA_Minor = m.Agency_FAA_Minor,
            Agency_QAL_Type0 = m.Agency_QAL_Type0, Agency_QAL_Type1 = m.Agency_QAL_Type1, Agency_QAL_Type2 = m.Agency_QAL_Type2,
            DateNeeded = m.DateNeeded, Project = m.Project, LaborCode = m.LaborCode
        };

        private void UpdateDevFromModel(DevRequest target, RequestModel m) {
            target.DevNumber = m.DevNumber; target.RequestTitle = m.RequestTitle; target.PreparedBy = m.PreparedBy;
            target.RequestedBy = m.RequestedBy;
            target.RequestDate = m.RequestDate; target.DescriptionOfChange = m.DescriptionOfChange;
            target.DocumentAffected = m.DocumentAffected; target.Revision = m.Revision;
            target.DescriptionFirstLine = m.DescriptionFirstLine; target.ChangeType = m.ChangeType;
            target.ApprovalAgencyNA = m.ApprovalAgencyNA;
            target.ReasonForChange = m.ReasonForChange; target.Justification = m.Justification;
            target.AttachmentPath = m.AttachmentPath;
            // Impact fields (previously missing)
            target.ImpactArtwork = m.ImpactArtwork; target.ImpactCustomerDrawing = m.ImpactCustomerDrawing;
            target.ImpactProductCert = m.ImpactProductCert; target.ImpactCNCFiles = m.ImpactCNCFiles;
            target.ImpactOIS = m.ImpactOIS; target.ImpactProductManual = m.ImpactProductManual;
            target.ImpactConfigurator = m.ImpactConfigurator; target.ImpactPartMarking = m.ImpactPartMarking;
            target.ImpactWebsite = m.ImpactWebsite; target.ImpactSoftware = m.ImpactSoftware;
            // Agency classification fields (previously missing)
            target.Agency_FAA_Major = m.Agency_FAA_Major; target.Agency_FAA_Minor = m.Agency_FAA_Minor;
            target.Agency_QAL_Type0 = m.Agency_QAL_Type0; target.Agency_QAL_Type1 = m.Agency_QAL_Type1;
            target.Agency_QAL_Type2 = m.Agency_QAL_Type2;
            // Disposition fields (previously only InField was mapped)
            target.DispositionInProcess = m.DispositionInProcess; target.DispositionInProcessType = m.DispositionInProcessType;
            target.DispositionOnOrder = m.DispositionOnOrder; target.DispositionOnOrderType = m.DispositionOnOrderType;
            target.DispositionStores = m.DispositionStores; target.DispositionStoresType = m.DispositionStoresType;
            target.DispositionInField = m.DispositionInField; target.DispositionInFieldType = m.DispositionInFieldType;
            // Request Info fields
            target.DateNeeded = m.DateNeeded; target.Project = m.Project; target.LaborCode = m.LaborCode;
        }

        // --- MapFrom methods: Maps DB entity → RequestModel for display & editing ---
        // IMPORTANT: All fields must be mapped here to avoid data loss on round-trip

        private RequestModel MapFromEwr(EwrRequest r) => new RequestModel { 
            Id = r.Id, RequestType = "EWR", EwrNumber = r.EwrNumber, RequestTitle = r.RequestTitle,
            PreparedBy = r.PreparedBy, RequestedBy = r.RequestedBy, RequestDate = r.RequestDate, Project = r.Project, IsComplete = r.IsComplete,
            DescriptionOfChange = r.DescriptionOfChange, AdditionalTaskNotes = r.AdditionalTaskNotes,
            IsAeroOemGroup = r.IsAeroOemGroup, AssignedTo = r.AssignedTo, CopyToOriginator = r.CopyToOriginator,
            DateCompleted = r.DateCompleted, ShipDate = r.ShipDate,
            IsSpecialsGroup = r.IsSpecialsGroup, IsStandardsGroup = r.IsStandardsGroup, StatusNotes = r.StatusNotes,
            CoNumber = r.CoNumber, DevNumber = r.DevNumber, Customer = r.Customer, DateNeeded = r.DateNeeded,
            ModelNumber = r.ModelNumber, LineNumber = r.LineNumber, ChargeNumber = r.ChargeNumber,
            AttachmentPath = r.AttachmentPath
        };

        private RequestModel MapFromEcn(EcnRequest r) => new RequestModel {
            Id = r.Id, RequestType = "ECN", EcnNumber = r.EcnNumber, RequestTitle = r.RequestTitle,
            PreparedBy = r.PreparedBy, RequestedBy = r.RequestedBy, RequestDate = r.RequestDate, DescriptionOfChange = r.DescriptionOfChange,
            DocumentAffected = r.DocumentAffected, Revision = r.Revision, DescriptionFirstLine = r.DescriptionFirstLine,
            ChangeType = r.ChangeType, ApprovalAgencyNA = r.ApprovalAgencyNA,
            ReasonForChange = r.ReasonForChange, Justification = r.Justification, AttachmentPath = r.AttachmentPath,
            ImpactArtwork = r.ImpactArtwork, ImpactCustomerDrawing = r.ImpactCustomerDrawing,
            ImpactProductCert = r.ImpactProductCert, ImpactCNCFiles = r.ImpactCNCFiles,
            ImpactOIS = r.ImpactOIS, ImpactProductManual = r.ImpactProductManual,
            ImpactConfigurator = r.ImpactConfigurator, ImpactPartMarking = r.ImpactPartMarking,
            ImpactWebsite = r.ImpactWebsite, ImpactSoftware = r.ImpactSoftware,
            Agency_FAA_Major = r.Agency_FAA_Major, Agency_FAA_Minor = r.Agency_FAA_Minor,
            Agency_QAL_Type0 = r.Agency_QAL_Type0, Agency_QAL_Type1 = r.Agency_QAL_Type1, Agency_QAL_Type2 = r.Agency_QAL_Type2,
            DispositionInProcess = r.DispositionInProcess, DispositionInProcessType = r.DispositionInProcessType,
            DispositionOnOrder = r.DispositionOnOrder, DispositionOnOrderType = r.DispositionOnOrderType,
            DispositionStores = r.DispositionStores, DispositionStoresType = r.DispositionStoresType,
            DispositionInField = r.DispositionInField, DispositionInFieldType = r.DispositionInFieldType,
            DateNeeded = r.DateNeeded, Project = r.Project, LaborCode = r.LaborCode
        };

        private RequestModel MapFromDev(DevRequest r) => new RequestModel {
            Id = r.Id, RequestType = "DEV", DevNumber = r.DevNumber, RequestTitle = r.RequestTitle,
            PreparedBy = r.PreparedBy, RequestedBy = r.RequestedBy, RequestDate = r.RequestDate, DescriptionOfChange = r.DescriptionOfChange,
            DocumentAffected = r.DocumentAffected, Revision = r.Revision, DescriptionFirstLine = r.DescriptionFirstLine,
            ChangeType = r.ChangeType, ApprovalAgencyNA = r.ApprovalAgencyNA,
            ReasonForChange = r.ReasonForChange, Justification = r.Justification, AttachmentPath = r.AttachmentPath,
            ImpactArtwork = r.ImpactArtwork, ImpactCustomerDrawing = r.ImpactCustomerDrawing,
            ImpactProductCert = r.ImpactProductCert, ImpactCNCFiles = r.ImpactCNCFiles,
            ImpactOIS = r.ImpactOIS, ImpactProductManual = r.ImpactProductManual,
            ImpactConfigurator = r.ImpactConfigurator, ImpactPartMarking = r.ImpactPartMarking,
            ImpactWebsite = r.ImpactWebsite, ImpactSoftware = r.ImpactSoftware,
            Agency_FAA_Major = r.Agency_FAA_Major, Agency_FAA_Minor = r.Agency_FAA_Minor,
            Agency_QAL_Type0 = r.Agency_QAL_Type0, Agency_QAL_Type1 = r.Agency_QAL_Type1, Agency_QAL_Type2 = r.Agency_QAL_Type2,
            DispositionInProcess = r.DispositionInProcess, DispositionInProcessType = r.DispositionInProcessType,
            DispositionOnOrder = r.DispositionOnOrder, DispositionOnOrderType = r.DispositionOnOrderType,
            DispositionStores = r.DispositionStores, DispositionStoresType = r.DispositionStoresType,
            DispositionInField = r.DispositionInField, DispositionInFieldType = r.DispositionInFieldType,
            DateNeeded = r.DateNeeded, Project = r.Project, LaborCode = r.LaborCode
        };
    }
}

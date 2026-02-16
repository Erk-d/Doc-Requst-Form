using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using DesktopApp.Models;
using Microsoft.Extensions.Logging;

namespace DesktopApp.Services
{
    public class AccessImportService
    {
        private readonly ILogger<AccessImportService> _logger;

        public AccessImportService(ILogger<AccessImportService> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Imports EWR records from an Access database (.mdb/.accdb).
        /// Uses batch saving (single transaction) and duplicate detection by EWR number.
        /// Returns a result summary with imported/skipped counts.
        /// </summary>
        public async System.Threading.Tasks.Task<ImportResult> ImportData(string filePath, RequestService requestService)
        {
            _logger.LogInformation("ImportData started for file: {FilePath}", filePath);
            
            return await System.Threading.Tasks.Task.Run(async () => {
                _logger.LogDebug("Process Architecture: {Arch}", (IntPtr.Size == 8 ? "x64" : "x86"));

                string[] providers = new[]
                {
                    "Microsoft.ACE.OLEDB.12.0",
                    "Microsoft.Jet.OLEDB.4.0"
                };

                foreach (var provider in providers)
                {
                    _logger.LogDebug("Attempting connection with provider: {Provider}", provider);
                    string connectionString = $"Provider={provider};Data Source={filePath};Persist Security Info=False;";
                    try
                    {
                        var records = ReadAccessRecords(connectionString, provider);
                        if (records.Count > 0)
                        {
                            _logger.LogInformation("Read {Count} records from Access using {Provider}, now batch saving...", records.Count, provider);
                            var (imported, skipped) = await requestService.BatchSaveEwrRequestsAsync(records);
                            return new ImportResult(imported, skipped, records.Count);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed with provider {Provider}", provider);
                    }
                }

                _logger.LogWarning("Import finished with 0 records");
                throw new Exception("Import failed. Check application logs for details (logs/app-yyyyMMdd.log).");
            });
        }

        /// <summary>
        /// Reads all records from the Access database into RequestModel objects (no DB writes here).
        /// </summary>
        private List<RequestModel> ReadAccessRecords(string connectionString, string provider)
        {
            var records = new List<RequestModel>();

            using (var connection = new OleDbConnection(connectionString))
            {
                connection.Open();
                _logger.LogInformation("Connected successfully using {Provider}", provider);
                
                string query = "SELECT * FROM [ewrno]";
                using (var command = new OleDbCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    var columns = new List<string>();
                    for (int i = 0; i < reader.FieldCount; i++) columns.Add(reader.GetName(i));
                    _logger.LogDebug("Columns found: {Columns}", string.Join(", ", columns));

                    if (!reader.HasRows)
                    {
                        _logger.LogWarning("Table 'ewrno' has no rows in {Provider}", provider);
                        return records;
                    }

                    int rowsProcessed = 0;
                    while (reader.Read())
                    {
                        rowsProcessed++;
                        try 
                        {
                            string? descValue = null;
                            if (columns.Contains("discriptions")) descValue = reader["discriptions"]?.ToString();
                            else if (columns.Contains("descriptions")) descValue = reader["descriptions"]?.ToString();
                            else if (columns.Contains("description")) descValue = reader["description"]?.ToString();

                            string? rawEwrNo = reader["ewrno"]?.ToString();
                            if (string.IsNullOrWhiteSpace(rawEwrNo) && columns.Contains("id"))
                            {
                                rawEwrNo = reader["id"]?.ToString();
                                _logger.LogDebug("Using 'id' column for EWR Number: {No}", rawEwrNo);
                            }

                            var request = new RequestModel
                            {
                                RequestType = "EWR",
                                EwrNumber = rawEwrNo,
                                CoNumber = columns.Contains("cono") ? reader["cono"]?.ToString() : null,
                                DevNumber = columns.Contains("devno") ? reader["devno"]?.ToString() : null,
                                
                                DescriptionFirstLine = descValue,
                                RequestTitle = (columns.Contains("project") ? reader["project"]?.ToString() : null) ?? "Imported Request",
                                PreparedBy = (columns.Contains("requestedby") ? reader["requestedby"]?.ToString() : null) ?? "Unknown",
                                
                                RequestDate = (columns.Contains("logindate") ? ParseDate(reader["logindate"]) : null) ?? DateTime.Today,
                                DateNeeded = columns.Contains("dateneeded") ? ParseDate(reader["dateneeded"]) : null,
                                ShipDate = columns.Contains("shipdate") ? ParseDate(reader["shipdate"]) : null,
                                DateCompleted = columns.Contains("datecomplete") ? ParseDate(reader["datecomplete"]) : null,
                                
                                ModelNumber = columns.Contains("modelno") ? reader["modelno"]?.ToString() : null,
                                LineNumber = columns.Contains("lineno") ? reader["lineno"]?.ToString() : null,
                                ChargeNumber = columns.Contains("chargeno") ? reader["chargeno"]?.ToString() : null,
                                
                                DescriptionOfChange = columns.Contains("taskdiscription") ? reader["taskdiscription"]?.ToString() : null,
                                AdditionalTaskNotes = columns.Contains("additionaltasknotes") ? reader["additionaltasknotes"]?.ToString() : null,
                                StatusNotes = columns.Contains("statusnotes") ? reader["statusnotes"]?.ToString() : null,
                                AssignedTo = columns.Contains("assignto") ? reader["assignto"]?.ToString() : null,
                                Project = columns.Contains("project") ? reader["project"]?.ToString() : null,
                                Customer = columns.Contains("customer") ? reader["customer"]?.ToString() : null,
                                
                                IsAeroOemGroup = columns.Contains("aerooemgroup") ? ParseBool(reader["aerooemgroup"]) : false,
                                IsSpecialsGroup = columns.Contains("specialsgroup") ? ParseBool(reader["specialsgroup"]) : false,
                                IsStandardsGroup = columns.Contains("standardsgroup") ? ParseBool(reader["standardsgroup"]) : false,
                                CopyToOriginator = columns.Contains("copytooriginator") ? ParseBool(reader["copytooriginator"]) : false,
                                IsComplete = columns.Contains("done") ? ParseBool(reader["done"]) : false
                            };

                            records.Add(request);
                        }
                        catch (Exception innerEx)
                        {
                            _logger.LogError(innerEx, "Error parsing row {Row} in {Provider}", rowsProcessed, provider);
                        }
                    }

                    _logger.LogInformation("Parsed {Parsed} of {Total} rows from Access", records.Count, rowsProcessed);
                }
            }

            return records;
        }

        private DateTime? ParseDate(object value)
        {
            if (value == null || value == DBNull.Value) return null;
            if (DateTime.TryParse(value.ToString(), out DateTime result)) return result;
            return null;
        }

        private bool ParseBool(object value)
        {
            if (value == null || value == DBNull.Value) return false;
            if (bool.TryParse(value.ToString(), out bool result)) return result;
            if (int.TryParse(value.ToString(), out int intVal)) return intVal != 0;
            return false;
        }
    }

    /// <summary>
    /// Result of an Access import operation.
    /// </summary>
    public record ImportResult(int Imported, int Skipped, int TotalRead);
}

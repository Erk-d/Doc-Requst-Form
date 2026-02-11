using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;

namespace DesktopApp.Services
{
    public class AccessImportService
    {
        public async System.Threading.Tasks.Task<int> ImportData(string filePath, RequestService requestService)
        {
            string hitPath = Path.Combine(Path.GetDirectoryName(filePath), "import_hit.txt");
            File.WriteAllText(hitPath, $"ImportData entered at {DateTime.Now}");
            
            return await System.Threading.Tasks.Task.Run(async () => {
                int importedCount = 0;
                var errors = new System.Text.StringBuilder();
                string logPath = Path.Combine(Path.GetDirectoryName(filePath), "import_debug.log");
                
                errors.AppendLine($"Import started at {DateTime.Now}");
                errors.AppendLine($"Process Architecture: {(IntPtr.Size == 8 ? "x64" : "x86")}");
                errors.AppendLine($"File path: {filePath}");

            string[] providers = new[]
            {
                "Microsoft.ACE.OLEDB.12.0",
                "Microsoft.Jet.OLEDB.4.0"
            };

            foreach (var provider in providers)
            {
                string connectionString = $"Provider={provider};Data Source={filePath};Persist Security Info=False;";
                try
                {
                    using (var connection = new OleDbConnection(connectionString))
                    {
                        connection.Open();
                        string query = "SELECT * FROM [ewrno]";
                        using (var command = new OleDbCommand(query, connection))
                        using (var reader = command.ExecuteReader())
                        {
                            // List all columns for debugging
                            var columns = new List<string>();
                            for (int i = 0; i < reader.FieldCount; i++) columns.Add(reader.GetName(i));
                            errors.AppendLine($"Columns found: {string.Join(", ", columns)}");

                            if (!reader.HasRows)
                            {
                                errors.AppendLine($"[{provider}] Connection successful, but table 'ewrno' has no rows.");
                            }
                            else
                            {
                                int rowsProcessed = 0;
                                while (reader.Read())
                                {
                                    rowsProcessed++;
                                    try 
                                    {
                                        // Dynamic mapping for the description field which seems to have a typo
                                        string? descValue = null;
                                        if (columns.Contains("discriptions")) descValue = reader["discriptions"]?.ToString();
                                        else if (columns.Contains("descriptions")) descValue = reader["descriptions"]?.ToString();
                                        else if (columns.Contains("description")) descValue = reader["description"]?.ToString();

                                        var request = new DesktopApp.Models.RequestModel
                                        {
                                            RequestType = "EWR",
                                            EwrNumber = reader["ewrno"]?.ToString(),
                                            CoNumber = reader["cono"]?.ToString(),
                                            
                                            DescriptionFirstLine = descValue,
                                            RequestTitle = reader["project"]?.ToString() ?? "Imported Request",
                                            PreparedBy = reader["requestedby"]?.ToString() ?? "Unknown",
                                            
                                            RequestDate = ParseDate(reader["logindate"]),
                                            DateNeeded = ParseDate(reader["dateneeded"]),
                                            ShipDate = ParseDate(reader["shipdate"]),
                                            DateCompleted = ParseDate(reader["datecomplete"]),
                                            
                                            ModelNumber = reader["modelno"]?.ToString(),
                                            LineNumber = reader["lineno"]?.ToString(),
                                            ChargeNumber = reader["chargeno"]?.ToString(),
                                            
                                            DescriptionOfChange = reader["taskdiscription"]?.ToString(),
                                            AdditionalTaskNotes = reader["additionaltasknotes"]?.ToString(),
                                            StatusNotes = reader["statusnotes"]?.ToString(),
                                            AssignedTo = reader["assignto"]?.ToString(),
                                            
                                            IsAeroOemGroup = ParseBool(reader["aerooemgroup"]),
                                            IsSpecialsGroup = ParseBool(reader["specialsgroup"]),
                                            IsStandardsGroup = ParseBool(reader["standardsgroup"]),
                                            CopyToOriginator = ParseBool(reader["copytooriginator"]),
                                            IsComplete = ParseBool(reader["done"])
                                        };

                                        await requestService.SaveRequestAsync(request);
                                        importedCount++;
                                    }
                                    catch (Exception innerEx)
                                    {
                                        errors.AppendLine($"Error on row {rowsProcessed} in {provider}: {innerEx.Message}");
                                        if (innerEx.InnerException != null)
                                            errors.AppendLine($"  Detail: {innerEx.InnerException.Message}");
                                    }
                                }
                            }
                        }
                    }
                    if (importedCount > 0) return importedCount;
                }
                catch (Exception ex)
                {
                    errors.AppendLine($"Failed with {provider}: {ex.Message}");
                }
            }

                if (importedCount == 0)
                {
                    File.WriteAllText(logPath, errors.ToString());
                    throw new Exception($"Import failed. Details logged to {logPath}\n\nSummary:\n{errors.ToString()}");
                }
                
                File.WriteAllText(logPath, $"Import Successful: {importedCount} records.\n\n{errors.ToString()}");
                return importedCount;
            });
        }

        private DateTime ParseDate(object value)
        {
            if (value == null || value == DBNull.Value) return DateTime.MinValue;
            if (DateTime.TryParse(value.ToString(), out DateTime result)) return result;
            return DateTime.MinValue; // Or handle as null if nullable
        }

        private bool ParseBool(object value)
        {
            if (value == null || value == DBNull.Value) return false;
            // Access booleans might be -1 for True, 0 for False, or True/False
            if (bool.TryParse(value.ToString(), out bool result)) return result;
            if (int.TryParse(value.ToString(), out int intVal)) return intVal != 0;
            return false;
        }
    }
}

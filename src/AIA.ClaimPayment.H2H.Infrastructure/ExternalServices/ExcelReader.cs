using AIA.ClaimPayment.H2H.Domain.Interfaces;
using OfficeOpenXml;
using Serilog;

namespace AIA.ClaimPayment.H2H.Infrastructure.ExternalServices;

public class ExcelReader : IExcelReader
{
    public async Task<List<T>> ReadAsync<T>(Stream fileStream, string sheetName = "Sheet1", CancellationToken ct = default) where T : class, new()
    {
        return await Task.Run(() =>
        {
            try
            {
                ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                
                var results = new List<T>();
                
                using var package = new ExcelPackage(fileStream);
                var worksheet = package.Workbook.Worksheets[sheetName];
                
                if (worksheet == null)
                {
                    throw new InvalidOperationException($"Worksheet '{sheetName}' not found.");
                }

                var rowCount = worksheet.Dimension.Rows;
                var colCount = worksheet.Dimension.Columns;

                // Get property names from the first row (header)
                var properties = typeof(T).GetProperties();
                var headerMap = new Dictionary<int, string>();

                for (int col = 1; col <= colCount; col++)
                {
                    var headerValue = worksheet.Cells[1, col].Text?.Trim();
                    if (!string.IsNullOrEmpty(headerValue))
                    {
                        var prop = properties.FirstOrDefault(p => 
                            p.Name.Equals(headerValue, StringComparison.OrdinalIgnoreCase));
                        if (prop != null)
                        {
                            headerMap[col] = prop.Name;
                        }
                    }
                }

                // Read data rows
                for (int row = 2; row <= rowCount; row++)
                {
                    var item = new T();
                    bool hasData = false;

                    foreach (var kvp in headerMap)
                    {
                        var col = kvp.Key;
                        var propName = kvp.Value;
                        var cellValue = worksheet.Cells[row, col].Text?.Trim();

                        if (!string.IsNullOrEmpty(cellValue))
                        {
                            var prop = properties.First(p => p.Name == propName);
                            var convertedValue = Convert.ChangeType(cellValue, prop.PropertyType);
                            prop.SetValue(item, convertedValue);
                            hasData = true;
                        }
                    }

                    if (hasData)
                    {
                        results.Add(item);
                    }
                }

                Log.Information("Excel file read successfully. Sheet: {SheetName}, Rows: {RowCount}", sheetName, results.Count);
                return results;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Excel file reading failed.");
                throw;
            }
        }, ct);
    }
}
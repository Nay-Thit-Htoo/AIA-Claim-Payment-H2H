namespace AIA.ClaimPayment.H2H.Domain.Interfaces;

public interface IExcelReader
{
    Task<List<T>> ReadAsync<T>(Stream fileStream, string sheetName = "Sheet1", CancellationToken ct = default) where T : class, new();
}
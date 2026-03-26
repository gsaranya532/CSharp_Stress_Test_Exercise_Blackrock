using PortfolioAnalysis.Interfaces;
using PortfolioAnalysis.Models;
using PortfolioAnalysis.Services;

public class LoanRepository : ErrorMessageRepository, ILoanRepository
{
    private readonly string _filePath;
    private readonly CSVdatareader _csvReader;
    private readonly ICacheService _cache;
    

    public LoanRepository(string filePath, CSVdatareader csvReader, ILogger<LoanRepository> logger, ICacheService cache) : base(logger)
    {
        _filePath = filePath;
        _csvReader = csvReader;
        _cache = cache;
    }

    public async Task<List<Loans>> GetLoansAsync()
    {
        try
        {
            return await _cache.GetOrAddAsync("loans", async () =>
            {
                return await _csvReader.GetRecordsFromCsvAsync<Loans>(_filePath);
            });
        }
        catch (Exception ex)
        {
            LogError(ex, "Error reading CSV file: {FilePath}", _filePath);
            throw;
        }
    }
}
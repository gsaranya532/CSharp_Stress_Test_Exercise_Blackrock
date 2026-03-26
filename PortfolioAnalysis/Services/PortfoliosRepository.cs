using PortfolioAnalysis.Interfaces;
using PortfolioAnalysis.Models;

namespace PortfolioAnalysis.Services
{
    public class PortfoliosRepository : ErrorMessageRepository, IPortfolioRepository
    {
        private readonly string _filePath;
        private readonly CSVdatareader _csvReader;
      
        private readonly ICacheService _cache;
        public PortfoliosRepository(string filePath, CSVdatareader csvReader, ILogger<PortfoliosRepository> logger, ICacheService cache) : base(logger)
        {

            _filePath = filePath;
            _csvReader = csvReader;
            _cache = cache;
        }


        public async Task<List<Portfolios>> GetPortfoliosAsync()
        {

            try
            {
                return await _cache.GetOrAddAsync("portfolios", async () =>
                {
                    return await _csvReader.GetRecordsFromCsvAsync<Portfolios>(_filePath);
                });

               
            }
            catch (Exception ex)
            {
                LogError(ex, "Error reading CSV file: {FilePath}", _filePath);
                throw;
            }

           
        }

    }
}

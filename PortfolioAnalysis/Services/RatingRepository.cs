using PortfolioAnalysis.Interfaces;
using PortfolioAnalysis.Models;

namespace PortfolioAnalysis.Services
{
    public class RatingRepository : ErrorMessageRepository, IRatingRepository
    {
        private readonly string _filePath;
        private readonly CSVdatareader _csvReader;
        private readonly ICacheService _cache;

        public RatingRepository(string filePath, CSVdatareader csvReader, ILogger<RatingRepository> logger,ICacheService cache) : base(logger)
        {

            _filePath = filePath;
            _csvReader = csvReader;
            _cache = cache;
        }

        public async Task<List<Ratings>> GetRatingsAsync()
        {
            try
            {
                return await _cache.GetOrAddAsync("ratings", async () =>
                {
                    return await _csvReader.GetRecordsFromCsvAsync<Ratings>(_filePath);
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

using PortfolioAnalysis.Models;

namespace PortfolioAnalysis.Interfaces
{
    public interface IRatingRepository
    {
        Task<List<Ratings>> GetRatingsAsync();
    }
}

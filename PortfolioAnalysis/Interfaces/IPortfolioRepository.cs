using PortfolioAnalysis.Models;

namespace PortfolioAnalysis.Interfaces
{
    public interface IPortfolioRepository
    {
        Task<List<Portfolios>> GetPortfoliosAsync();
    }
}

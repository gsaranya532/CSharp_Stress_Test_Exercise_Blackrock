using PortfolioAnalysis.Models;

namespace PortfolioAnalysis.Interfaces
{
    public interface ILoanRepository
    {
        Task<List<Loans>> GetLoansAsync();
    }
}

using PortfolioAnalysis.Models;

namespace PortfolioAnalysis.Interfaces
{
    public interface ICalcService
    {
        Task<List<Calculation>> RunScenarioAsync(Dictionary<string, decimal> countryShocks);
    }
}

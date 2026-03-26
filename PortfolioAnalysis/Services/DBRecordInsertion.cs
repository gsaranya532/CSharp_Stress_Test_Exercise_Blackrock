using PortfolioAnalysis.Data;
using PortfolioAnalysis.Models.Database;

namespace PortfolioAnalysis.Services
{
    public class DBRecordInsertion
    {
        private readonly AppDbContext _context;

        public DBRecordInsertion(AppDbContext context)
        {
            _context = context;
        }

        public async Task SaveRunAsync(List<CountryInput> inputs, List<PortfolioResult> results, int duration)
        {
            var CalculationLog = new CalculationLog
            {
                RunDateTime = DateTime.Now,
                DurationMs = duration,
                Inputs = inputs,
                Results = results
            };

            await _context.CalculationLogs.AddAsync(CalculationLog);      
            await _context.SaveChangesAsync();
        }
       
    }
}

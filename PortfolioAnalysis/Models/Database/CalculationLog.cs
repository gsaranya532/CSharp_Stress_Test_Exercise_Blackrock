using System.ComponentModel.DataAnnotations;

namespace PortfolioAnalysis.Models.Database
{
    public class CalculationLog
    {
        [Key]
        public int RunId { get; set; }
        public DateTime RunDateTime { get; set; }
        public int? DurationMs { get; set; }

        public List<CountryInput> Inputs { get; set; } = new List<CountryInput>();
        public List<PortfolioResult> Results { get; set; } = new List<PortfolioResult>();
    }
}


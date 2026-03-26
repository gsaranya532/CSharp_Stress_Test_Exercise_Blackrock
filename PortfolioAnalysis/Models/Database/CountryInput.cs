namespace PortfolioAnalysis.Models.Database
{
    public class CountryInput
    {
        public int Id { get; set; }

        public int RunId { get; set; }
        public required CalculationLog Run { get; set; }

        public string? CountryCode { get; set; }
        public decimal PercentageChange { get; set; }
    }
}


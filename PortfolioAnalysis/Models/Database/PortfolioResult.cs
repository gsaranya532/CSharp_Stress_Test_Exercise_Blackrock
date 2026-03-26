namespace PortfolioAnalysis.Models.Database
{
    public class PortfolioResult
    {
        public int Id { get; set; }

        public int RunId { get; set; }
        public required CalculationLog Run { get; set; }

        public string? PortfolioName { get; set; }

        public decimal TotalLoanAmount { get; set; }
        public decimal TotalCollateralValue { get; set; }
        public decimal ScenarioCollateralValue { get; set; }
        public decimal ExpectedLoss { get; set; }
    }
}
namespace PortfolioAnalysis.Models
{
    public class Calculation
    {
        public int PortId { get; set; }
        public string? PortName { get; set; }
        public decimal TotalOutstandingAmount { get; set; }
        public decimal TotalCollateral { get; set; }
        public decimal TotalScenarioCollateral { get; set; }
        public decimal TotalExpectedLoss { get; set; }
        public decimal RecoveryRate { get; set; }
        public decimal LGD { get; set; }
        public int RunId { get; set; }
    }
}

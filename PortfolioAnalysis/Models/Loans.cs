using CsvHelper.Configuration.Attributes;

namespace PortfolioAnalysis.Models
{
    public class Loans
    {
        [Name("Loan_ID")]
        public int LoanId { get; set; }
        [Name("Port_ID")]
        public int PortId { get; set; }
        public decimal OriginalLoanAmount{ get; set; }
        public decimal OutstandingAmount{ get; set; }

        public decimal CollateralValue{ get; set; }
        public string? CreditRating { get; set; }
    }
}

using CsvHelper.Configuration.Attributes;

namespace PortfolioAnalysis.Models
{
    public class Portfolios
    {
        [Name("Port_ID")]
        public int PortId { get; set; }

        [Name("Port_Country")]
        public string? PortCountry { get; set; }
        [Name("Port_Name")]
        public string? PortName{ get; set; }

        [Name("Port_CCY")]
        public string? PortCCY  { get; set; }
    }
}

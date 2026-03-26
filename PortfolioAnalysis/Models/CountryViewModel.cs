using System.ComponentModel.DataAnnotations;

namespace PortfolioAnalysis.Models
{
    public class CountryViewModel
    {
        public string? CountryCode { get; set; }

        public string? PortName { get; set; }
        [RegularExpression(@"^-?\d+(\.\d{1,2})?$",
        ErrorMessage = "Please enter a valid percentage (up to 2 decimals, e.g., -5.12).")]
        [Range(-9.99, 9.99, ErrorMessage = "Value must be between -9.99 and 9.99")]
        public decimal? PercentageChanged { get; set; }
    }

    public class ScenarioInputViewModel
    {
        public List<CountryViewModel> Country { get; set; } = new List<CountryViewModel>();
    }
}

using PortfolioAnalysis.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PortfolioAnalysis.Helpers
{
    public static class CalcHelper
    {

        // Country Shocks
        public static Dictionary<string, decimal> Countryratechanged(ScenarioInputViewModel model)
        {
            if (model?.Country == null)
                return new Dictionary<string, decimal>();

            return model.Country
                .Where(c => c.PercentageChanged.HasValue && c.PercentageChanged.Value != 0)
               .GroupBy(c => c.PortName?.Trim().ToUpper())
                .ToDictionary(
                    g => g.Key!,
                    g => g.Last().PercentageChanged.GetValueOrDefault()
                );
        }

       // Calculate Shock
        public static decimal CalculateRate(string country, Dictionary<string, decimal> shocks)
        {
            return !string.IsNullOrEmpty(country) &&
                   shocks.TryGetValue(country.ToUpper(), out var shock)
                ? shock
                : 0;
        }

        
        //  Get Probability of Default (PD)
     
        public static decimal GetPD(string rating, Dictionary<string, decimal> ratingDict)
        {
            return !string.IsNullOrEmpty(rating) &&
                   ratingDict.TryGetValue(rating, out var pd)
                ? pd
                : 0;
        }

       
        // Calculate Recovery Rate
      
        public static decimal CalculateRecoveryRate(decimal scenarioCollateral, decimal OriginalLoanamount)
        {
            if (OriginalLoanamount == 0)
                return 0;

            return scenarioCollateral / OriginalLoanamount;
        }

        // Calculate LGD (Loss Given Default)
      
        public static decimal CalculateLGD(decimal recoveryRate)
        {
            return (1 - recoveryRate);
        }

    
        // Calculate Expected Loss
   
        public static decimal CalculateExpectedLoss(decimal pd, decimal lgd, decimal outstandingAmount)
        {
            return pd * lgd * outstandingAmount;
        }
    }
}
using PortfolioAnalysis.Helpers;
using PortfolioAnalysis.Interfaces;
using PortfolioAnalysis.Models;
using PortfolioAnalysis.Models.Database;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace PortfolioAnalysis.Services
{
    public class CalculationService :ICalcService
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IPortfolioRepository _portfolioRepository;
        private readonly IRatingRepository _ratingRepository;
        private readonly DBRecordInsertion _dbRecordInsertion;

        public CalculationService(ILoanRepository loanRepository, IPortfolioRepository portfolioRepository, IRatingRepository ratingRepository, DBRecordInsertion dbRecordInsertion )
        {
            _loanRepository = loanRepository;
            _portfolioRepository = portfolioRepository;
            _ratingRepository = ratingRepository;
            _dbRecordInsertion = dbRecordInsertion;
        }

        public async Task<List<Calculation>> RunScenarioAsync(Dictionary<string, decimal> changedrate)
        {
            try
            {
                var startTime = DateTime.Now;

                // Load data
                var loansT = _loanRepository.GetLoansAsync();
                var ratingsT = _ratingRepository.GetRatingsAsync();
                var portfolioT = _portfolioRepository.GetPortfoliosAsync();

                await Task.WhenAll(loansT, ratingsT, portfolioT);

                var loans = loansT.Result;
                var ratings = ratingsT.Result;
                var portfolios = portfolioT.Result;

                if (loans == null || loans.Count == 0)
                    return new List<Calculation>();

                // rating  (PD)
                var ratingDict = ratings
                    .Where(r => !string.IsNullOrEmpty(r.Rating))
                    .ToDictionary(
                        r => r.Rating!,
                        r => Convert.ToDecimal(r.ProbablilityOfDefault)
                    );

                // country               
                var portDict = portfolios.ToDictionary(p => p.PortId);
                var selectedPortNames = changedrate.Keys.ToHashSet();

                var resultsDict = new Dictionary<(int PortId, string PortName), Calculation>();

                foreach (var loan in loans)
                {
                    if (!portDict.TryGetValue(loan.PortId, out var portfolio))
                        continue;

                    var portName = portfolio.PortName;

                    if (string.IsNullOrWhiteSpace(portName) ||
                        !selectedPortNames.Contains(portName))
                        continue;

                    var changeRate = changedrate[portName];

                    var scenarioCollateral = loan.CollateralValue * changeRate;

                    var recoveryRate = CalcHelper.CalculateRecoveryRate(
                        scenarioCollateral,
                        loan.OriginalLoanAmount);

                    var lgd = CalcHelper.CalculateLGD(recoveryRate);

                    var pd = CalcHelper.GetPD(
                        loan.CreditRating ?? string.Empty,
                        ratingDict);

                    var expectedLoss = CalcHelper.CalculateExpectedLoss(
                        pd,
                        lgd,
                        loan.OutstandingAmount);

                    var key = (portfolio.PortId, portName);

                    if (!resultsDict.TryGetValue(key, out var calc))
                    {
                        calc = new Calculation
                        {
                            PortId = portfolio.PortId,
                            PortName = portName
                        };
                        resultsDict[key] = calc;
                    }

                    calc.TotalOutstandingAmount += loan.OutstandingAmount;
                    calc.TotalCollateral += loan.CollateralValue;
                    calc.TotalScenarioCollateral += scenarioCollateral;
                    calc.TotalExpectedLoss += expectedLoss;

                }             
                var results = resultsDict.Values
                    .Select(r =>
                    {
                        r.TotalOutstandingAmount = Math.Round(r.TotalOutstandingAmount, 2);
                        r.TotalCollateral = Math.Round(r.TotalCollateral, 2);
                        r.TotalScenarioCollateral = Math.Round(r.TotalScenarioCollateral, 2);
                        r.TotalExpectedLoss = Math.Round(r.TotalExpectedLoss, 2);
                        return r;
                    })
                    .OrderBy(r => r.PortId)
                    .ToList();

                // Logging
                var log = new CalculationLog
                {
                    RunDateTime = startTime,
                    DurationMs = (int)(DateTime.Now - startTime).TotalMilliseconds
                };

                // DB Inputs
                var dbInputs = changedrate.Select(c => new CountryInput
                {
                    CountryCode = c.Key,
                    PercentageChange = c.Value,
                    Run = log
                }).ToList();

                // DB Results
                var dbResults = results.Select(r => new PortfolioResult
                {
                    Run = log,
                    PortfolioName = r.PortName,
                    TotalLoanAmount = r.TotalOutstandingAmount,
                    TotalCollateralValue = r.TotalCollateral,
                    ScenarioCollateralValue = r.TotalScenarioCollateral,
                    ExpectedLoss = r.TotalExpectedLoss
                }).ToList();

                // Save to DB
                await _dbRecordInsertion.SaveRunAsync(
                    dbInputs,
                    dbResults,
                    log.DurationMs ?? 0
                );

                return results;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in RunScenarioAsync: {ex.Message}");
                return new List<Calculation>();
            }
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using PortfolioAnalysis.Helpers;
using PortfolioAnalysis.Interfaces;
using PortfolioAnalysis.Models;
using PortfolioAnalysis.Models.Database;
using PortfolioAnalysis.Services;
using System.Diagnostics;

namespace PortfolioAnalysis.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        
        private readonly IPortfolioRepository _portfolioRepository;
        private readonly ICalcService _calcservice;
        private readonly ILoanRepository _loanRepository;
      

        public HomeController(ILogger<HomeController> logger, IPortfolioRepository portfolioRepository, ICalcService calcservice, ILoanRepository loanRepository)
        {
            _logger = logger;
            _portfolioRepository = portfolioRepository;
            _calcservice = calcservice;
            _loanRepository = loanRepository;
        }
        public async Task<IActionResult> Index()
        {


            var loansT = _loanRepository.GetLoansAsync();           
            var portfolioT = _portfolioRepository.GetPortfoliosAsync();

            await Task.WhenAll(loansT,  portfolioT);
            var loans = loansT.Result;           
            var portfolios = portfolioT.Result;

            var loanPortfolioIds = loans.Select(l => l.PortId).ToHashSet();

            var countries = portfolios
                .Where(p => loanPortfolioIds.Contains(p.PortId))
                .OrderBy(p => p.PortId)
                .Select(p => new CountryViewModel
                {
                    PortName = p.PortName,
                    CountryCode = p.PortCountry,
                    PercentageChanged = 0
                })
                .ToList();

            var model = new ScenarioInputViewModel
            {
                Country = countries.Select(c => new CountryViewModel
                {
                    CountryCode = c.CountryCode,
                    PortName=c.PortName,
                    PercentageChanged = 0  
                }).ToList()
            };


            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> RunScenario(ScenarioInputViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model); 
            }

            if (model?.Country == null || !model.Country.Any())
                return View("Index", model);

            try
            {
                var countryShocks = CalcHelper.Countryratechanged(model);

                var result = await _calcservice.RunScenarioAsync(countryShocks);

                return View("ResultView", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error running scenario calculation");
                return View("Error");
            }
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

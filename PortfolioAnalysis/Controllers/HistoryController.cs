using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioAnalysis.Data;
using PortfolioAnalysis.Models.Database;

public class HistoryController : Controller
{
    private readonly AppDbContext _context;

    public HistoryController(AppDbContext context)
    {
        _context = context;
    }

    // Show all past runs
    public async Task<IActionResult> Index()
    {
        var runs = await _context.CalculationLogs
                                 .OrderByDescending(r => r.RunDateTime)
                                 .ToListAsync();

        if (runs == null || !runs.Any())
            return View(new List<CalculationLog>());

        return View(runs);
    }

    // Show details of a single run
    public async Task<IActionResult> Details(int id)
    {
        var run = await _context.CalculationLogs
                                 .Include(r => r.Inputs)
                                .Include(r => r.Results)
                                .FirstOrDefaultAsync(r => r.RunId == id);

        if (run == null) return NotFound();
        return View(run);
    }
}
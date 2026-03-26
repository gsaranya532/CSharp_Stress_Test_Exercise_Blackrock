using Microsoft.EntityFrameworkCore;
using PortfolioAnalysis.Models.Database;
using System;

namespace PortfolioAnalysis.Data
{
   
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<CalculationLog> CalculationLogs { get; set; }
        public DbSet<CountryInput> CountryInputs { get; set; }
        public DbSet<PortfolioResult> PortfolioResults { get; set; }
    }
}

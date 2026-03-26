using Microsoft.EntityFrameworkCore;
using PortfolioAnalysis.Data;
using PortfolioAnalysis.Interfaces;
using PortfolioAnalysis.Services;
using Microsoft.Extensions.Caching.Memory;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// CSV helper service
builder.Services.AddSingleton<CSVdatareader>();


// Repositories with CSV file paths
var basePath = Directory.GetCurrentDirectory();
builder.Services.AddSingleton<ILoanRepository>(provider =>
    new LoanRepository(
        Path.Combine(basePath, "wwwroot", "datacsv", "loans.csv"),
        provider.GetRequiredService<CSVdatareader>(),
        provider.GetRequiredService<ILogger<LoanRepository>>(),
         provider.GetRequiredService<ICacheService>()
    )
);
builder.Services.AddSingleton<IPortfolioRepository>(provider =>
    new PortfoliosRepository(
        Path.Combine(basePath, "wwwroot", "datacsv", "portfolios.csv"),
        provider.GetRequiredService<CSVdatareader>(),
        provider.GetRequiredService<ILogger<PortfoliosRepository>>(),
         provider.GetRequiredService<ICacheService>()
    )
);
builder.Services.AddSingleton<IRatingRepository>(provider =>
    new RatingRepository(
        Path.Combine(basePath, "wwwroot", "datacsv", "ratings.csv"),
        provider.GetRequiredService<CSVdatareader>(),
        provider.GetRequiredService<ILogger<RatingRepository>>(),
         provider.GetRequiredService<ICacheService>()
    )
);
builder.Services.AddScoped<ICalcService, CalculationService>();

builder.Services.AddScoped<CalculationService>();
builder.Services.AddScoped<DBRecordInsertion>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddMemoryCache();
builder.Services.AddSingleton<ICacheService, CacheService>();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate(); // Creates tables in SQL DB if they don’t exist
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.Run();

using Microsoft.Extensions.Logging;
namespace PortfolioAnalysis.Services
{
    public class ErrorMessageRepository
    {
        protected readonly ILogger _logger;

        public ErrorMessageRepository(ILogger logger)
        {
            _logger = logger;
        }

        protected void LogError(Exception ex, string message, params object[] args)
        {
            _logger.LogError(ex, message, args);
        }

        protected void LogInfo(string message, params object[] args)
        {
            _logger.LogInformation(message, args);
        }
    }
}

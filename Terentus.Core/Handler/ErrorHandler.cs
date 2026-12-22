using Microsoft.Extensions.Logging;

namespace Terentus.Core.Handler
{
    public class ErrorHandler(ILogger<ErrorHandler> _logger)
    {
        public async Task ExecuteAsync(Func<Task> action)
        {
            try
            {
                await action();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred.");
            }
        }
    }
}

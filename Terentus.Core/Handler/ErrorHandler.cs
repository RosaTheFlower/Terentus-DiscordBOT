namespace Terentus.Core.Handler
{
    public class ErrorHandler
    {
        public static async Task ExecuteAsync(Func<Task> action)
        {
            try
            {
                await action();
            }
            catch (Exception ex)
            {
                BotLogger.Log(LogLevel.Error, $"An error occurred: {ex.ToString()}", nameof(ErrorHandler));
            }
        }
    }
}

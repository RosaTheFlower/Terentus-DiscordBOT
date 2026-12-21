using Microsoft.Extensions.Logging;

namespace Terentus.Core
{
    internal static class BotLogger
    {
        private static readonly ILogger logger;

        static BotLogger()
        {
            logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger("BotLogger");
        }

        public static void Log(LogLevel level, string message, string? source = null)
        {
            message = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}]{(string.IsNullOrEmpty(source) ? string.Empty : $" <{source}>")} {message}";
            switch (level)
            {
                case LogLevel.Trace:
                    logger.LogTrace(message);
                    break;
                case LogLevel.Debug:
                    logger.LogDebug(message);
                    break;
                case LogLevel.Information:
                    logger.LogInformation(message);
                    break;
                case LogLevel.Warning:
                    logger.LogWarning(message);
                    break;
                case LogLevel.Error:
                    logger.LogError(message);
                    break;
                case LogLevel.Critical:
                    logger.LogCritical(message);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(level), level, null);
            }
        }
    }

    public enum LogLevel
    {
        Trace,
        Debug,
        Information,
        Warning,
        Error,
        Critical
    }
}

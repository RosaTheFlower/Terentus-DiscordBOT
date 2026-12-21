using Discord.Interactions;
using Discord.WebSocket;
using DotNetEnv;
using Microsoft.Extensions.Configuration;
using System.Reflection;
using Terentus.Core.Events;
using Terentus.Core.Handler;

namespace Terentus.Core
{
    internal class Program
    {
        // Define a static readonly string to hold the source log name, which is the name of the Program class.
        private readonly static string _sourceLog = typeof(Program).Name;
        // Define a static readonly IConfiguration object to hold the configuration settings, which is built from the appsettings.json file.
        private static readonly IConfiguration _configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .Build();
        // Define a Discord SocketClient
        private static DiscordSocketClient _client = new DiscordSocketClient();
        private static InteractionService _interactions = new(_client);

        static async Task Main(string[] args)
        {
            BotLogger.Log(LogLevel.Information, "Bot Starting.", _sourceLog);
            Env.TraversePath().Load(); // Load environment variables from .env file

            var result = await StartBot();
            if (!result)
            {
                BotLogger.Log(LogLevel.Error, "Bot failed to start.", _sourceLog);
                return;
            }

            _client.Ready += () =>
            {
                BotLogger.Log(LogLevel.Information, "Bot is connected and ready.", _sourceLog);
                return Task.CompletedTask;
            };
            await Task.Delay(-1); // Keep the application running indefinitely
        }

        internal static async Task<bool> StartBot()
        {
            try
            {
                var _token = Environment.GetEnvironmentVariable(_configuration["BotToken"]!);
                if (string.IsNullOrWhiteSpace(_token))
                {
                    BotLogger.Log(LogLevel.Error, "Bot token is not configured.", _sourceLog);
                    return false;
                }

                // Register the interaction modules from the current assembly
                await _interactions.AddModulesAsync(
                    Assembly.GetExecutingAssembly(), null
                );

                _client.Ready += () => ErrorHandler.ExecuteAsync(RegisterCommandsAsync);
                _client.InteractionCreated += interaction => ErrorHandler.ExecuteAsync(() => HandleInteractionAsync(interaction));
                _client.JoinedGuild += guild => ErrorHandler.ExecuteAsync(() => JoinedGuildEvent.ExecuteAsync(guild)) ;

                // Try Login
                await _client.LoginAsync(Discord.TokenType.Bot, _token);
                await _client.StartAsync();

                return true;
            }
            catch (Exception ex)
            {
                BotLogger.Log(LogLevel.Error, $"An error occurred while starting the bot: {ex.Message}", _sourceLog);
                return false;
            }
        }

        // Register commands globally when the bot is ready
        private static async Task RegisterCommandsAsync()
        {
            await _interactions.RegisterCommandsGloballyAsync();
        }
        private static async Task HandleInteractionAsync(SocketInteraction interaction)
        {
            var context = new SocketInteractionContext(_client, interaction);
            await _interactions.ExecuteCommandAsync(context, null);
        }
    }
}

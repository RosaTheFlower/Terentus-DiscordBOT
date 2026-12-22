using Discord.Interactions;
using Discord.WebSocket;
using Discord;
using Discord.Commands;
using DotNetEnv;
using Microsoft.Extensions.Configuration;
using System.Reflection;
using Terentus.Core.Commands;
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
        private static DiscordSocketClient _client = new(new DiscordSocketConfig
        {
            GatewayIntents = GatewayIntents.AllUnprivileged | GatewayIntents.MessageContent
        });
        private static InteractionService _interactions = new(_client);
        private static CommandService _commands = new();
        private static bool _replyBots = false;
        private static string _botPrefix = "!";

        static async Task Main(string[] args)
        {
            BotLogger.Log(LogLevel.Information, "Bot Starting.", _sourceLog);
            LoadEnv();

            var result = await StartBot();
            if (!result)
            {
                BotLogger.Log(LogLevel.Error, "Bot failed to start.", _sourceLog);
                return;
            }

            await Task.Delay(-1); // Keep the application running indefinitely
        }

        private static void LoadEnv()
        {
            Env.TraversePath().Load(); // Load environment variables from .env file
            bool.TryParse(_configuration["BotConfiguration:ReplyOtherBots"], out _replyBots);
            var prefix = _configuration["BotConfiguration:BotPrefix"];
            _botPrefix = string.IsNullOrWhiteSpace(prefix) ? "!" : prefix;
        }

        internal static async Task<bool> StartBot()
        {
            try
            {
                var _token = Environment.GetEnvironmentVariable(_configuration["BotConfiguration:BotToken"]!);
                if (string.IsNullOrWhiteSpace(_token))
                {
                    BotLogger.Log(LogLevel.Error, "Bot token is not configured.", _sourceLog);
                    return false;
                }

                // Register the interaction modules from the current assembly
                await _interactions.AddModulesAsync(
                    Assembly.GetExecutingAssembly(), null
                );

                await _commands.AddModulesAsync(Assembly.GetExecutingAssembly(), null);
                _client.MessageReceived += message => ErrorHandler.ExecuteAsync(() => HandleMessageAsync(message));

                _client.Ready += () => ErrorHandler.ExecuteAsync(RegisterCommandsAsync);
                _client.InteractionCreated += interaction => ErrorHandler.ExecuteAsync(() => HandleInteractionAsync(interaction));

                // Register EVENTS
                _client.JoinedGuild += guild => ErrorHandler.ExecuteAsync(() => GuildEvent.Joined(guild));
                _client.LeftGuild += guild => ErrorHandler.ExecuteAsync(() => GuildEvent.Left(guild));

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
            BotLogger.Log(LogLevel.Information, "Bot is connected and ready.", _sourceLog);
            await _interactions.RegisterCommandsGloballyAsync();
        }

        private static async Task HandleInteractionAsync(SocketInteraction interaction)
        {
            var context = new SocketInteractionContext(_client, interaction);
            await _interactions.ExecuteCommandAsync(context, null);
        }

        private static async Task HandleMessageAsync(SocketMessage message)
        {
            if (message is not SocketUserMessage userMessage) return;
            if (userMessage.Author.Id == _client.CurrentUser.Id) return;
            if (userMessage.Author.IsBot && !_replyBots) return;

            int argPos = 0;
            if (!userMessage.HasStringPrefix(_botPrefix, ref argPos) &&
                !userMessage.HasMentionPrefix(_client.CurrentUser, ref argPos))
            {
                await RollCommand.HandleMessageAsync(_client, userMessage);
                return;
            }

            var context = new SocketCommandContext(_client, userMessage);
            await _commands.ExecuteAsync(context, argPos, null);
        }
    }
}

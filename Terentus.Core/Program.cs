using Discord;
using Discord.Commands;
using Discord.Interactions;
using Discord.WebSocket;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualBasic;
using Superpower.Model;
using System.Reflection;
using Terentus.Core.Commands;
using Terentus.Core.Events;
using Terentus.Core.Handler;
using Terentus.Data.Model;
using Terentus.Data.Services;

namespace Terentus.Core
{
    internal class Program
    {
        // Define a static readonly string to hold the source log name, which is the name of the Program class.
        private readonly static string _sourceLog = typeof(Program).Name;

        static async Task Main(string[] args)
        {
            BotLogger.Log(LogLevel.Information, "Bot Starting.", _sourceLog);
            Env.TraversePath().Load();
            var builder = Host.CreateApplicationBuilder(args);

            // SERVICES
            builder.Services.AddDbContextFactory<TerentusDbContext>(options =>
            options.UseSqlServer(
                Environment.GetEnvironmentVariable("SSMS_CONNECTION_STRING")
            ));
            builder.Services.AddSingleton<ServerService>();
            builder.Services.AddSingleton<GuildEvent>();
            // END SERVICES

            builder.Services.AddSingleton<InteractionService>(services =>
                new InteractionService(
                    services.GetRequiredService<DiscordSocketClient>()
            ));

            builder.Services.AddSingleton(new DiscordSocketClient(
                new DiscordSocketConfig
                {
                    GatewayIntents = GatewayIntents.AllUnprivileged | GatewayIntents.MessageContent
                }));

            builder.Services.AddSingleton<CommandService>();
            builder.Services.AddHostedService<DiscordBotService>();

            await builder.Build().RunAsync();
        }
    }

    public class DiscordBotService(DiscordSocketClient _client, InteractionService _interactions, CommandService _commands, IServiceProvider _services, IConfiguration _configuration, GuildEvent _guildEvent) : IHostedService
    {
        private readonly static string _sourceLog = typeof(Program).Name;
        private static bool _replyBots = false;
        private static string _botPrefix = "!";

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            LoadEnv();
            var result = await StartBot();
            if (!result)
            {
                BotLogger.Log(LogLevel.Error, "Bot failed to start.", _sourceLog);
                throw new InvalidOperationException("Bot failed to start.");
            }
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            await _client.StopAsync();
            await _client.LogoutAsync();
            BotLogger.Log(LogLevel.Information, "Bot logging out.", _sourceLog);
        }

        internal async Task<bool> StartBot()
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
                    Assembly.GetExecutingAssembly(), _services
                );

                await _commands.AddModulesAsync(Assembly.GetExecutingAssembly(), _services);
                _client.MessageReceived += message => ErrorHandler.ExecuteAsync(() => HandleMessageAsync(message));

                _client.Ready += () => ErrorHandler.ExecuteAsync(RegisterCommandsAsync);
                _client.InteractionCreated += interaction => ErrorHandler.ExecuteAsync(() => HandleInteractionAsync(interaction));

                // Register EVENTS
                _client.JoinedGuild += guild => ErrorHandler.ExecuteAsync(() => _guildEvent.Joined(guild));
                _client.LeftGuild += guild => ErrorHandler.ExecuteAsync(() => _guildEvent.Left(guild));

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
        private async Task RegisterCommandsAsync()
        {
            BotLogger.Log(LogLevel.Information, "Bot is connected and ready.", _sourceLog);
            await _interactions.RegisterCommandsGloballyAsync();
        }

        private async Task HandleInteractionAsync(SocketInteraction interaction)
        {
            var context = new SocketInteractionContext(_client, interaction);
            var result = await _interactions.ExecuteCommandAsync(context, _services);
            if (!result.IsSuccess) BotLogger.Log(LogLevel.Error, result.ErrorReason, _sourceLog);
        }

        private async Task HandleMessageAsync(SocketMessage message)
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
            var result = await _commands.ExecuteAsync(context, argPos, _services);
            if (!result.IsSuccess) BotLogger.Log(LogLevel.Error, result.ErrorReason, _sourceLog);
        }


        public void LoadEnv()
        {
            bool.TryParse(_configuration["BotConfiguration:ReplyOtherBots"], out _replyBots);
            var prefix = _configuration["BotConfiguration:BotPrefix"];
            _botPrefix = string.IsNullOrWhiteSpace(prefix) ? "!" : prefix;
        }
    }
}

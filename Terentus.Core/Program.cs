using Discord;
using Discord.Commands;
using Discord.Interactions;
using Discord.WebSocket;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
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
        static async Task Main(string[] args)
        {
            Env.TraversePath().Load();
            var builder = Host.CreateApplicationBuilder(args);

            // Logger
            builder.Logging.AddSimpleConsole(options =>
            {
                options.TimestampFormat = "[yyyy-MM-dd HH:mm:ss] ";
            });
            // End Logger

            // SERVICES
            builder.Services.AddDbContextFactory<TerentusDbContext>(options =>
            options.UseSqlServer(
                Environment.GetEnvironmentVariable("SSMS_CONNECTION_STRING")
            ));
            builder.Services.AddSingleton<ServerService>();
            builder.Services.AddSingleton<GuildEvent>();
            // END SERVICES

            builder.Services.AddSingleton<ErrorHandler>();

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

    public class DiscordBotService(DiscordSocketClient _client, InteractionService _interactions, CommandService _commands, IServiceProvider _services, IConfiguration _configuration, GuildEvent _guildEvent, ILogger<DiscordBotService> _logger, ErrorHandler _errorHandler) : IHostedService
    {
        private static bool _replyBots = false;
        private static string _botPrefix = "!";

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Bot Starting.");
            LoadEnv();
            var result = await StartBot();
            if (!result)
            {
                _logger.LogError("Bot failed to start.");
                throw new InvalidOperationException("Bot failed to start.");
            }
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            await _client.StopAsync();
            await _client.LogoutAsync();
            _logger.LogInformation("Bot logging out.");
        }

        internal async Task<bool> StartBot()
        {
            try
            {
                var _token = Environment.GetEnvironmentVariable(_configuration["BotConfiguration:BotToken"]!);
                if (string.IsNullOrWhiteSpace(_token))
                {
                    _logger.LogError("Bot token is not configured.");
                    return false;
                }

                // Register the interaction modules from the current assembly
                await _interactions.AddModulesAsync(
                    Assembly.GetExecutingAssembly(), _services
                );

                await _commands.AddModulesAsync(Assembly.GetExecutingAssembly(), _services);
                _client.MessageReceived += message => _errorHandler.ExecuteAsync(() => HandleMessageAsync(message));

                _client.Ready += () => _errorHandler.ExecuteAsync(RegisterCommandsAsync);
                _client.InteractionCreated += interaction => _errorHandler.ExecuteAsync(() => HandleInteractionAsync(interaction));

                // Register EVENTS
                _client.JoinedGuild += guild => _errorHandler.ExecuteAsync(() => _guildEvent.Joined(guild));
                _client.LeftGuild += guild => _errorHandler.ExecuteAsync(() => _guildEvent.Left(guild));

                // Try Login
                await _client.LoginAsync(Discord.TokenType.Bot, _token);
                await _client.StartAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while starting the bot.");
                return false;
            }
        }

        // Register commands globally when the bot is ready
        private async Task RegisterCommandsAsync()
        {
            _logger.LogInformation("Bot is connected and ready.");
            await _interactions.RegisterCommandsGloballyAsync();
        }

        private async Task HandleInteractionAsync(SocketInteraction interaction)
        {
            var context = new SocketInteractionContext(_client, interaction);
            var result = await _interactions.ExecuteCommandAsync(context, _services);
            if (!result.IsSuccess) _logger.LogError("{ErrorReason}", result.ErrorReason);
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
            if (!result.IsSuccess) _logger.LogError("{ErrorReason}", result.ErrorReason);
        }


        public void LoadEnv()
        {
            bool.TryParse(_configuration["BotConfiguration:ReplyOtherBots"], out _replyBots);
            var prefix = _configuration["BotConfiguration:BotPrefix"];
            _botPrefix = string.IsNullOrWhiteSpace(prefix) ? "!" : prefix;
        }
    }
}

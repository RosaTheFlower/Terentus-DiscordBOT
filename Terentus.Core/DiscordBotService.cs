using Discord.Commands;
using Discord.Interactions;
using Discord.WebSocket;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Terentus.Core.Commands;
using Terentus.Core.Events;
using Terentus.Core.Handler;

namespace Terentus.Core
{
    public class DiscordBotService(DiscordSocketClient _client,
                                   InteractionService _interactions,
                                   CommandService _commands,
                                   IServiceProvider _services,
                                   IConfiguration _configuration,
                                   GuildEvent _guildEvent,
                                   ILogger<DiscordBotService> _logger,
                                   ErrorHandler _errorHandler) : IHostedService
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
        private bool _commandsRegistered;
        private async Task RegisterCommandsAsync()
        {
            _logger.LogInformation("Bot is connected and ready.");
            if (_commandsRegistered) return;

            await _interactions.RegisterCommandsGloballyAsync();
            _commandsRegistered = true;
        }

        private async Task HandleInteractionAsync(SocketInteraction interaction)
        {
            var context = new SocketInteractionContext(_client, interaction);
            var result = await _interactions.ExecuteCommandAsync(context, _services);
            if (!result.IsSuccess)
            {
                switch (result.Error)
                {
                    case InteractionCommandError.UnknownCommand:
                        break;

                    case InteractionCommandError.BadArgs:
                    case InteractionCommandError.ParseFailed:
                    case InteractionCommandError.UnmetPrecondition:
                        _logger.LogWarning($"{result.ErrorReason}");
                        break;

                    default:
                        _logger.LogError($"{result.ErrorReason}");
                        break;
                }
            }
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
            if (!result.IsSuccess)
            {
                switch (result.Error)
                {
                    case CommandError.UnknownCommand:
                        break;

                    case CommandError.BadArgCount:
                    case CommandError.ParseFailed:
                    case CommandError.UnmetPrecondition:
                        _logger.LogWarning($"{result.ErrorReason}");
                        break;

                    default:
                        _logger.LogError($"{result.ErrorReason}");
                        break;
                }
            }
        }

        public void LoadEnv()
        {
            bool.TryParse(_configuration["BotConfiguration:ReplyOtherBots"], out _replyBots);
            var prefix = _configuration["BotConfiguration:BotPrefix"];
            _botPrefix = string.IsNullOrWhiteSpace(prefix) ? "!" : prefix;
        }
    }
}

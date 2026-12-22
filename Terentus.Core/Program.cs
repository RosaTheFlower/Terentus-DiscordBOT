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
}

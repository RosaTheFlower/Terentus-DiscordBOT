using Discord.Commands;
using Discord.Interactions;
using Discord.WebSocket;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Terentus.Core.Commands
{
    internal class PingCommand : CommandHelper
    {
        internal static Task RespondAsync(object context)
        {
            var client = GetClient(context);
            return RespondAsync(context, $"Pong! {client.Latency}ms");
        }
    }

    public class PingCommandSlash : InteractionModuleBase<SocketInteractionContext>
    {
        [SlashCommand("ping", "Verifica a latência do bot.")]
        public async Task SlashPingAsync()
        {
            await PingCommand.RespondAsync(Context);
        }
    }

    public class PingCommandPrefix : ModuleBase<SocketCommandContext>
    {
        [Command("ping")]
        [Alias("p")]
        [Discord.Commands.Summary("Checks the bot's latency.")]
        public async Task CommandPingAsync()
        {
            await PingCommand.RespondAsync(Context);
        }
    }
}

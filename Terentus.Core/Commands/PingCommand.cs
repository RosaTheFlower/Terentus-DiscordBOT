using Discord.Interactions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Terentus.Core.Commands
{
    public class PingCommand : InteractionModuleBase<SocketInteractionContext>
    {
        [SlashCommand("ping", "Verifica a latência do bot.")]
        public async Task PingAsync()
        {
            await RespondAsync($"Pong! {Context.Client.Latency}ms");
        }
    }
}

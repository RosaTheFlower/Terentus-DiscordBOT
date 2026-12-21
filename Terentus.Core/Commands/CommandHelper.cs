using Discord.Commands;
using Discord.Interactions;
using Discord.WebSocket;
using System;
using System.Collections.Generic;
using System.Text;

namespace Terentus.Core.Commands
{
    internal abstract class CommandHelper
    {
        protected static DiscordSocketClient GetClient(object context)
        {
            return context switch
            {
                SocketCommandContext prefix => prefix.Client,
                SocketInteractionContext slash => slash.Client,
                _ => throw new ArgumentException("Unsupported context.")
            };
        }

        protected static Task RespondAsync(object context, string message)
        {
            return context switch
            {
                SocketCommandContext prefix =>
                    prefix.Channel.SendMessageAsync(message),

                SocketInteractionContext slash =>
                    slash.Interaction.RespondAsync(message),

                _ => throw new ArgumentException("Unsupported context.")
            };
        }
    }
}
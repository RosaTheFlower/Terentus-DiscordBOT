using Discord.Commands;
using Discord.Interactions;

namespace Terentus.Core.Commands
{
    internal class PingCommand : CommandHelper
    {
        internal static Task ExecuteAsync(object context)
        {
            var client = GetClient(context);
            return RespondAsync(context, $"Pong! {client.Latency}ms");
        }
    }

    public class PingCommandSlash : InteractionModuleBase<SocketInteractionContext>
    {
        [SlashCommand(PingTable.Name, PingTable.Description)]
        public Task SlashPingAsync()
        {
            return PingCommand.ExecuteAsync(Context);
        }
    }

    public class PingCommandPrefix : ModuleBase<SocketCommandContext>
    {
        [Command(PingTable.Name)]
        [Alias(PingTable.Alias)]
        [Discord.Commands.Summary(PingTable.Description)]
        public Task PrefixPingAsync()
        {
            return PingCommand.ExecuteAsync(Context);
        }
    }
}

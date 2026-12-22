using Discord;
using Discord.Commands;
using Discord.Interactions;
using Discord.WebSocket;
using Terentus.Core.Commands.Parser;

namespace Terentus.Core.Commands
{
    internal class RollCommand : CommandHelper
    {
        internal static Task ExecuteAsync(object context, string expression)
        {
            return RespondAsync(context, RollCommandParser.Parse(expression));
        }

        internal static Task HandleMessageAsync(DiscordSocketClient client, SocketUserMessage message)
        {
            if (!RollCommandParser.IsDiceExpression(message.Content))
                return Task.CompletedTask;

            var context = new SocketCommandContext(client, message);
            return ExecuteAsync(context, message.Content);
        }
    }

    public class RollCommandSlash : InteractionModuleBase<SocketInteractionContext>
    {
        [SlashCommand(RollTable.Name, RollTable.Description)]
        public Task SlashRollAsync(string expression = "d6")
        {
            return RollCommand.ExecuteAsync(Context, expression);
        }
    }

    public class RollCommandPrefix : ModuleBase<SocketCommandContext>
    {
        [Command(RollTable.Name)]
        [Discord.Commands.Summary(RollTable.Description)]
        public Task PrefixRollAsync([Remainder] string expression = "d6")
        {
            return RollCommand.ExecuteAsync(Context, expression);
        }
    }
}

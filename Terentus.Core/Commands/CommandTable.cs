namespace Terentus.Core.Commands
{
    public static class PingTable
    {
        public const string Name = "ping";
        public const string Alias = "p";
        public const string Description = "Displays the bot's current gateway latency in milliseconds.";
    }

    public static class RollTable
    {
        public const string Name = "roll";
        public const string Alias = "d";
        public const string Description = "Rolls dice and displays the results.";
    }
}

using Discord.WebSocket;
using System;
using System.Collections.Generic;
using System.Text;
using Terentus.Data.Services;
using Terentus.Dto.Server;

namespace Terentus.Core.Events
{
    public class GuildEvent
    {
        public static async Task Joined(SocketGuild guild)
        {
            var server = new ServerJoin
            {
                ServerId = guild.Id,
                ServerName = guild.Name,
                ServerOwnerId = guild.OwnerId,
                ServerUsers = guild.MemberCount
            };

            var _service = new ServerService();
            await _service.AddGuildAsync(server);
        }

        public static async Task Left(SocketGuild guild)
        {
            var server = new ServerJoin
            {
                ServerId = guild.Id
            };

            var _service = new ServerService();
            await _service.LeftGuild(server);
        }
    }
}

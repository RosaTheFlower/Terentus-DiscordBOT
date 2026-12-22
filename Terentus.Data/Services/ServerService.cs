using Microsoft.EntityFrameworkCore;
using Terentus.Data.Entities;
using Terentus.Data.Model;
using Terentus.Dto.Server;

namespace Terentus.Data.Services
{
    public class ServerService
    {
        public async Task AddGuildAsync(ServerJoin serverDTO)
        {
            var factory = new TerentusDbContextFactory();
            await using var context = factory.CreateDbContext([]);

            if (string.IsNullOrEmpty(serverDTO.ServerName))
            {
                throw new ArgumentException("Server name cannot be null or empty", nameof(serverDTO.ServerName));
            }

            var alredyExist = await context.TbServers.FirstOrDefaultAsync(x => x.ServerId == serverDTO.ServerId);
            if (alredyExist is not null)
            {
                alredyExist.ServerSwitch = true;
                await context.SaveChangesAsync();
                return;
            }

            var server = new TbServer
            {
                ServerName = serverDTO.ServerName,
                ServerUsers = serverDTO.ServerUsers ?? 0,
                ServerOwnerId = serverDTO.ServerOwnerId,
                ServerRegisterTime = DateTime.UtcNow,
                ServerSwitch = true,
                ServerId = serverDTO.ServerId
            };

            context.TbServers.Add(server);
            await context.SaveChangesAsync();
        }

        public async Task LeftGuild(ServerJoin serverDTO)
        {
            var factory = new TerentusDbContextFactory();
            await using var context = factory.CreateDbContext([]);

            var alredyExist = await context.TbServers.FirstOrDefaultAsync(x => x.ServerId == serverDTO.ServerId);
            if (alredyExist is null) return;

            alredyExist.ServerSwitch = false;

            await context.SaveChangesAsync();
        }
    }
}

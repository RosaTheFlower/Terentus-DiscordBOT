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
    }
}

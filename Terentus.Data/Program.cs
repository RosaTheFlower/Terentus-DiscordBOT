using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Terentus.Data.Model;

namespace Terentus.Data
{
    internal class Program
    {
        public readonly static string _sourceService = "OnService";

        static async Task Main(string[] args)
        {
            var factory = new TerentusDbContextFactory();
            await using var context = factory.CreateDbContext(args);
            await context.Database.MigrateAsync();
        }
    }
}

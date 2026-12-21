using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Terentus.Data.Model;

namespace Terentus.Data
{
    internal class Program
    {
        // Define a static readonly string to hold the source log name, which is the name of the Program class.
        private readonly static string _sourceLog = typeof(Program).Name;
        public readonly static string _sourceService = "OnService";

        static async Task Main(string[] args)
        {
            Env.TraversePath().Load();
            var connectionString = Environment.GetEnvironmentVariable("SSMS_CONNECTION_STRING");
            if (string.IsNullOrEmpty(connectionString))
            {
                DbLogger.Log(LogLevel.Critical, "Connection string is not set in environment variables.", _sourceLog);
                return;
            }

            var options = new DbContextOptionsBuilder<TerentusDbContext>()
                .UseSqlServer(connectionString)
                .Options;
            using var context = new TerentusDbContext(options);

            await context.Database.MigrateAsync();
        }
    }
}

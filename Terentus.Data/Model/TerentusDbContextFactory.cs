using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Terentus.Data.Model
{
    public class TerentusDbContextFactory
    : IDesignTimeDbContextFactory<TerentusDbContext>
    {
        // Define a static readonly string to hold the source log name, which is the name of the Program class.
        private readonly static string _sourceLog = typeof(Program).Name;

        public TerentusDbContext CreateDbContext(string[] args)
        {
            Env.TraversePath().Load();

            var connectionString = Environment.GetEnvironmentVariable("SSMS_CONNECTION_STRING");
            if (string.IsNullOrEmpty(connectionString))
            {
                DbLogger.Log(LogLevel.Critical, "Connection string is not set in environment variables.", _sourceLog);
                throw new InvalidOperationException("Connection string is not set in environment variables.");
            }

            var options = new DbContextOptionsBuilder<TerentusDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            return new TerentusDbContext(options);
        }
    }
}

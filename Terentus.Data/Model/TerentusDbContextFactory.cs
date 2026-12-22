using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Terentus.Data.Model
{
    public class TerentusDbContextFactory
    : IDesignTimeDbContextFactory<TerentusDbContext>
    {
        public TerentusDbContext CreateDbContext(string[] args)
        {
            Env.TraversePath().Load();

            var connectionString = Environment.GetEnvironmentVariable("SSMS_CONNECTION_STRING");
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string is not set in environment variables.");
            }

            var options = new DbContextOptionsBuilder<TerentusDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            return new TerentusDbContext(options);
        }
    }
}

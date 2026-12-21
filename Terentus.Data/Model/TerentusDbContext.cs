using Microsoft.EntityFrameworkCore;
using Terentus.Data.Entities;

namespace Terentus.Data.Model;

public class TerentusDbContext : DbContext
{
    public TerentusDbContext(
        DbContextOptions<TerentusDbContext> options
    ) : base(options) { }

    public DbSet<TbServer> TbServers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
    }
}

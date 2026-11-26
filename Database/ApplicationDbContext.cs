using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ShambleLog.Core.Entities;
using ShambleLog.Core.Middleware;
using ShambleLog.PostgreSQL.Configurations;

namespace Database;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options), IEFCoreLoggingDbContext
{
    public DbSet<LogEntry> LogEntries { get; set; }
    public DbSet<CategoryLevel> LogCategoryLevels { get; set; }
    public DbSet<EFCoreEntry> EFCoreEntries { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfiguration(new LogEntryConfiguration());
        builder.ApplyConfiguration(new CategoryLevelConfiguration());
        builder.ApplyConfiguration(new EFCoreEntryConfiguration());
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}

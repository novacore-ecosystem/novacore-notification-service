using Microsoft.EntityFrameworkCore;

using NovaCore.Notifications.Domain.Templates;
using NovaCore.Notifications.Persistence.Engine;

namespace NovaCore.Notifications.UnitTests.Persistence;

public sealed class NotificationDbContextTests
{
    private readonly NotificationDbContext _context = new NotificationDbContextFactory().CreateDbContext([]);

    [Fact]
    public void Model_IsValid_AndTablesAreSnakeCase()
    {
        var tables = _context.Model
            .GetEntityTypes()
            .Select(x => x.GetTableName())
            .ToList();

        tables.ShouldContain("notification_templates");
        tables.ShouldContain("recipients");
        tables.Count.ShouldBe(7);
    }

    [Fact]
    public void KeysetAndRoleQueries_Translate()
    {
        var after = Guid.CreateVersion7();
        List<string> roles = ["admin"];

        var sql = _context.Recipients
            .Where(x => x.Roles.Any(role => roles.Contains(role)))
            .Where(x => x.Id.CompareTo(after) > 0)
            .ToQueryString();

        sql.ShouldContain("recipients");
    }
}

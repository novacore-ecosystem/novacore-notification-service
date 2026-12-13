using Microsoft.EntityFrameworkCore;

using NovaCore.Notifications.Persistence.Contexts.Recipients.Read;
using NovaCore.Notifications.Persistence.Engine;

namespace NovaCore.Notifications.UnitTests.Persistence;

public sealed class RecipientSearchTests
{
    private readonly NotificationDbContext _context = new NotificationDbContextFactory().CreateDbContext([]);

    [Fact]
    public void Matching_SearchAndRole_FiltersInTheDatabase()
    {
        var sql = RecipientReadService
            .Matching(
                _context.Recipients,
                "An",
                "admin")
            .ToQueryString();

        sql.ShouldContain("lower(");
        sql.ShouldContain("roles");
        sql.ShouldContain("WHERE");
    }

    [Fact]
    public void Matching_NothingGiven_DoesNotFilter()
    {
        var sql = RecipientReadService
            .Matching(
                _context.Recipients,
                " ",
                null)
            .ToQueryString();

        sql.ShouldNotContain("WHERE");
    }
}

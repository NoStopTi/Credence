using Microsoft.EntityFrameworkCore;
using SkeletonApp.Infrastructure.SharedContext.Data;

namespace SkeletonApp.Domain.Tests.Security;

public class UtcDatesTests
{
    [Fact]
    public void EveryDateOfTheModel_KeepsItsTimeZone()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=model_only")
            .Options;
        using var context = new AppDbContext(null!, options);

        var dates = context.Model.GetEntityTypes()
            .SelectMany(entity => entity.GetProperties())
            .Where(property => (Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType) == typeof(DateTime))
            .ToList();

        Assert.NotEmpty(dates);
        Assert.All(dates, property => Assert.Equal("timestamp with time zone", property.GetColumnType()));
    }
}

using Microsoft.EntityFrameworkCore;
using SkeletonApp.Infrastructure.SharedContext.Data;

namespace SkeletonApp.Domain.Tests.Security;

public class UtcDatesTests
{
    [Fact]
    public void EveryDateOfTheModel_IsReadBackAsUtc()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseMySql("Server=localhost;Database=model_only", new MySqlServerVersion(new Version(9, 7, 4)))
            .Options;
        using var context = new AppDbContext(null!, options);

        var dates = context.Model.GetEntityTypes()
            .SelectMany(entity => entity.GetProperties())
            .Where(property => (Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType) == typeof(DateTime))
            .ToList();

        Assert.NotEmpty(dates);
        Assert.All(dates, property => Assert.IsType<UtcDateTimeConverter>(property.GetValueConverter()));
    }
}

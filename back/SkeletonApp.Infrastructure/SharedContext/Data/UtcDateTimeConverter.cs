using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace SkeletonApp.Infrastructure.SharedContext.Data;

/// <summary>
/// Every date is stored in UTC, but MySQL gives it back without that mark. Restoring it here makes
/// the API send the "Z", without which a browser reads the value as local time.
/// </summary>
public sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => value,
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));

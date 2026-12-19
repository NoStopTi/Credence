namespace SkeletonApp.Infrastructure.SharedContext.Data;

/// <summary>
/// PostgreSQL compares text by case and accent. Text columns use this collation, which does not,
/// except the hashes and secrets, which must match exactly.
/// </summary>
public static class DatabaseCollations
{
    public const string IgnoreCaseAndAccents = "ignore_case_and_accents";
}

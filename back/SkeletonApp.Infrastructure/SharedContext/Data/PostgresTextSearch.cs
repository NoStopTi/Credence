// Source: ai.library/csharp/db/PostgresTextSearch.cs v1.0
// PostgresTextSearch.cs — case- and accent-insensitive equality, ordering and substring search on PostgreSQL with EF Core.
// Why two mechanisms: a non-deterministic ICU collation makes "=", IN, ORDER BY and UNIQUE indexes ignore case and accents
// (like MySQL utf8mb4_0900_ai_ci), but PostgreSQL <= 17 raises an error for LIKE, ILIKE, strpos and so on over such a column.
// PostgreSQL 18 accepts LIKE and strpos on it (already ignoring case and accents), but still refuses ILIKE and regular
// expressions (~, ~*, SIMILAR TO): searches written with Fold work on both versions, so keep using Fold.
// So substring search folds both sides with f_fold (lower(unaccent(x))) and compares with LIKE ... ESCAPE, over a
// column read with COLLATE "C" (otherwise the column collation is inherited by the function result and LIKE fails).
//
// Setup, once per database (put the statements in a migration):
//   migrationBuilder.Sql(PostgresTextSearch.InstallSql);        // extension unaccent + IMMUTABLE f_fold
//   migrationBuilder.Sql(PostgresTextSearch.UninstallSql);      // in Down
// Setup, once per model (OnModelCreating, after the entity configurations):
//   modelBuilder.UsePostgresTextSearch();                                   // maps PostgresTextSearch.Fold -> f_fold(x COLLATE "C")
//   modelBuilder.UseCaseAccentInsensitiveText("ci_ai");                     // collation as the default of every text column
//   (a column that must stay exact, e.g. a hash: property.UseCollation(PostgresTextSearch.ExactCollation))
// Usage in a query:
//   var pattern = PostgresTextSearch.ContainsPattern(term);                 // escapes % _ \ and wraps with %
//   query.Where(x => EF.Functions.Like(PostgresTextSearch.Fold(x.Name), PostgresTextSearch.Fold(pattern), PostgresTextSearch.LikeEscape));
// The pattern is folded by the database too (both sides use the same function), so client and server never disagree.
// Requires Npgsql.EntityFrameworkCore.PostgreSQL 9.x and the "unaccent" extension (shipped with the standard postgres images).
// Version 1.0 — 2026-12-15.

using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace SkeletonApp.Infrastructure.SharedContext.Data;

public static class PostgresTextSearch
{
    public const string FoldFunctionName = "f_fold";
    public const string ExactCollation = "C";
    public const string LikeEscape = "\\";

    /// <summary>Immutable on purpose (usable in an expression index): the dictionary is qualified and the search_path fixed.</summary>
    public const string InstallSql =
        "CREATE EXTENSION IF NOT EXISTS unaccent WITH SCHEMA public;\n" +
        "CREATE OR REPLACE FUNCTION public." + FoldFunctionName + "(value text) RETURNS text\n" +
        "LANGUAGE sql IMMUTABLE STRICT PARALLEL SAFE\n" +
        "SET search_path = pg_catalog, public\n" +
        "RETURN lower(public.unaccent('public.unaccent'::regdictionary, value));";

    public const string UninstallSql = "DROP FUNCTION IF EXISTS public." + FoldFunctionName + "(text);";

    /// <summary>Only translated by the database; calling it in memory throws.</summary>
    public static string Fold(string value) =>
        throw new NotSupportedException($"{nameof(Fold)} runs inside a database query only.");

    /// <summary>"%term%" with the LIKE wildcards of the term escaped, so "50%" and "a_b" are searched literally.</summary>
    public static string ContainsPattern(string term)
    {
        ArgumentNullException.ThrowIfNull(term);
        return "%" + term.Replace(LikeEscape, LikeEscape + LikeEscape).Replace("%", LikeEscape + "%").Replace("_", LikeEscape + "_") + "%";
    }

    public static ModelBuilder UsePostgresTextSearch(this ModelBuilder modelBuilder)
    {
        var method = typeof(PostgresTextSearch).GetMethod(nameof(Fold), BindingFlags.Public | BindingFlags.Static, [typeof(string)])!;

        modelBuilder.HasDbFunction(method).HasTranslation(arguments =>
            new SqlFunctionExpression(
                FoldFunctionName,
                [new CollateExpression(arguments[0], ExactCollation)],
                nullable: true,
                argumentsPropagateNullability: [true],
                typeof(string),
                typeMapping: arguments[0].TypeMapping));

        return modelBuilder;
    }

    /// <summary>
    /// Makes the (non-deterministic) collation the default of every text column that did not choose one,
    /// and declares it in the model. Call after the entity configurations.
    /// </summary>
    public static ModelBuilder UseCaseAccentInsensitiveText(this ModelBuilder modelBuilder, string collationName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(collationName);

        modelBuilder.HasCollation(collationName, locale: "und-u-ks-level1", provider: "icu", deterministic: false);

        foreach (var entity in modelBuilder.Model.GetEntityTypes())
            foreach (var property in entity.GetProperties())
                if (StoredAsText(property) && property.GetCollation() is null)
                    property.SetCollation(collationName);

        return modelBuilder;
    }

    /// <summary>The type the database sees: the converter's provider type when there is one, else the CLR type.</summary>
    private static bool StoredAsText(IReadOnlyProperty property) =>
        (property.GetProviderClrType() ?? property.GetValueConverter()?.ProviderClrType ?? property.ClrType) == typeof(string);
}

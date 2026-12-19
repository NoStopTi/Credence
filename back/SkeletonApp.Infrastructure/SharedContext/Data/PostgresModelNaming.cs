// Source: ai.library/csharp/db/PostgresModelNaming.cs v1.0
// PostgresModelNaming.cs — lowercase names for every key, foreign key and index of an EF Core model on PostgreSQL.
// Why: PostgreSQL keeps the case of a quoted name, and EF always quotes, so "PK_users" would need quotes in pgAdmin and psql.
// Tables and columns are named by the project (constants); this covers the names EF derives by itself
// (PK_/FK_/IX_ + table + columns of join tables and foreign keys).
// Usage (OnModelCreating, after the entity configurations): modelBuilder.LowercaseConstraintNames();
// Version 1.0 — 2026-12-15.

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace SkeletonApp.Infrastructure.SharedContext.Data;

public static class PostgresModelNaming
{
    public static ModelBuilder LowercaseConstraintNames(this ModelBuilder modelBuilder)
    {
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            var table = StoreObjectIdentifier.Create(entity, StoreObjectType.Table);

            if (table is null)
                continue;

            if (entity.FindPrimaryKey() is { } primaryKey && primaryKey.GetName(table.Value) is { } primaryKeyName)
                primaryKey.SetName(primaryKeyName.ToLowerInvariant());

            foreach (var foreignKey in entity.GetForeignKeys())
            {
                var principal = StoreObjectIdentifier.Create(foreignKey.PrincipalEntityType, StoreObjectType.Table);

                if (principal is not null && foreignKey.GetConstraintName(table.Value, principal.Value) is { } constraintName)
                    foreignKey.SetConstraintName(constraintName.ToLowerInvariant());
            }

            foreach (var index in entity.GetIndexes())
                if (index.GetDatabaseName(table.Value) is { } indexName)
                    index.SetDatabaseName(indexName.ToLowerInvariant());
        }

        return modelBuilder;
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace ClickUp.Platform.u20201a293.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

    public static class ModelBuilderExtensions
    {
        // -------------------------------------------
        // Apply snake_case + plural for table names
        // -------------------------------------------
        public static void UseSnakeCaseWithPluralizedNamingConvention(this ModelBuilder builder)
        {
            foreach (var entity in builder.Model.GetEntityTypes())
            {
                // Original table name
                var originalTableName = entity.GetTableName();
                if (string.IsNullOrWhiteSpace(originalTableName)) continue;

                // Convert to snake_case + plural
                var newTableName = originalTableName.ToSnakeCase() + "s";
                entity.SetTableName(newTableName);

                // Apply snake_case to column names
                foreach (var property in entity.GetProperties())
                {
                    var columnName = property.GetColumnName(StoreObjectIdentifier.Table(newTableName, null))
                                     ?? property.Name;

                    property.SetColumnName(columnName.ToSnakeCase());
                }
            }
        }

        // -------------------------------------------
        // CreatedAt / UpdatedAt automatic behavior
        // (Exam does not require implementation)
        // -------------------------------------------
        public static void UseCreatedUpdatedDate(this ModelBuilder builder)
        {
            // Intentionally left empty for exam
        }
    }

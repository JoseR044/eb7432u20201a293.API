using ClickUp.Platform.u20201a293.Folder.Domain.Model.Aggregates;
using ClickUp.Platform.u20201a293.Folder.Domain.Model.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClickUp.Platform.u20201a293.Folder.Infrastructure.Persistence.EFC.Configuration;

public class FolderEntityTypeConfiguration : IEntityTypeConfiguration<Folder>
{
    public void Configure(EntityTypeBuilder<Folder> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .IsRequired()
            .ValueGeneratedOnAdd();

        builder.Property(x => x.SpaceId)
            .IsRequired();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.VisibilityType)
            .HasConversion(
                v => (int)v,
                v => (EVisibilityType)v)
            .IsRequired();

        builder.Property(x => x.CreatedByValue)
            .IsRequired()
            .HasMaxLength(100);

        builder.Ignore(x => x.CreatedBy);

        builder.Property(x => x.GeneratedAt)
            .IsRequired();
    }
}
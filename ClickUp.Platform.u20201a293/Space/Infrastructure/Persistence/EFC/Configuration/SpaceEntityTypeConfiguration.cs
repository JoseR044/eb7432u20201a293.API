using ClickUp.Platform.u20201a293.Space.Domain.Model.Aggregates;
using ClickUp.Platform.u20201a293.Space.Domain.Model.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClickUp.Platform.u20201a293.Space.Infrastructure.Persistence.EFC.Configuration;

public class SpaceEntityTypeConfiguration : IEntityTypeConfiguration<Space>
{
    public void Configure(EntityTypeBuilder<Space> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .IsRequired()
            .ValueGeneratedOnAdd();

        builder.Property(x => x.WorkSpaceId)
            .IsRequired();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.ColorTag)
            .IsRequired()
            .HasMaxLength(7); 

        builder.Property(x => x.State)
            .HasConversion(
                v => (int)v,
                v => (EState)v)
            .IsRequired();

     
        builder.HasData(
            new
            {
                Id = 1,
                WorkSpaceId = 4,
                Name = "school",
                State = EState.Active,
                ColorTag = "#AABBCC"
            },
            new
            {
                Id = 2,
                WorkSpaceId = 3,
                Name = "family",
                State = EState.Inactive,
                ColorTag = "#A52019"
            },
            new
            {
                Id = 3,
                WorkSpaceId = 2,
                Name = "friends",
                State = EState.Active,
                ColorTag = "#00913F"
            },
            new
            {
                Id = 4,
                WorkSpaceId = 6,
                Name = "sport",
                State = EState.Active,
                ColorTag = "#F5F5DC"
            });
    }
}
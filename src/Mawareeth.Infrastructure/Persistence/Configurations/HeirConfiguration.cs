using Mawareeth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mawareeth.Infrastructure.Persistence.Configurations;

public sealed class HeirConfiguration : IEntityTypeConfiguration<Heir>
{
    public void Configure(EntityTypeBuilder<Heir> builder)
    {
        builder.HasKey(h => h.Id);
        builder.Property(h => h.Id).ValueGeneratedOnAdd();
        builder.Property(h => h.Type).HasConversion<string>().IsRequired();
        builder.Property(h => h.Count).IsRequired();
        builder.Property(h => h.IsBlocked).IsRequired();
        builder.Property(h => h.ShareNumerator).IsRequired();
        builder.Property(h => h.ShareDenominator).IsRequired();

        builder.Ignore(h => h.CalculatedShare);
    }
}
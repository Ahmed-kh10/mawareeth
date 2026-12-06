using Mawareeth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mawareeth.Infrastructure.Persistence.Configurations;

public sealed class InheritanceCaseConfiguration : IEntityTypeConfiguration<InheritanceCase>
{
    public void Configure(EntityTypeBuilder<InheritanceCase> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.UserId).IsRequired();
        builder.Property(c => c.Status).HasConversion<string>().IsRequired();
        builder.Property(c => c.CreatedAtUtc).IsRequired();

        // _heirs فيلد خاص جوه InheritanceCase — بنقول لـ EF Core يوصله عن طريقه
        // مباشرة بدل ما يحتاج Setter عام (كده الـ Encapsulation فضل محفوظ)
        builder.HasMany<Heir>("Heirs")
            .WithOne()
            .HasForeignKey("InheritanceCaseId")
            .IsRequired();

        builder.Navigation("Heirs").HasField("_heirs").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
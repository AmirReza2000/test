using testi.Core.Domain.Categories.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace testi.Infra.Data.Sql.Commands.Categories.Configs;

public sealed class CategoryConfig : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.Property(c => c.BusinessId).IsRequired();
        builder.HasIndex(c => c.BusinessId).IsUnique();

        builder.Property(c => c.Name).HasMaxLength(30).IsRequired();
        builder.Property(c => c.CoverImage).HasMaxLength(500);
        builder
            .HasMany(a => a.Courses)
            .WithOne(a => a.Category)
            .HasForeignKey(c => c.Id)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
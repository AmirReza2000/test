using testi.Core.Domain.Courses.Entities;
using testi.Core.Resources.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace testi.Infra.Data.Sql.Commands.Courses.Configs;

public sealed class CourseConfig : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.Property(c => c.Title).HasMaxLength(CourseConsts.TitleMaxLength).IsUnicode().IsRequired();
        builder.Property(c => c.DurationInHours).HasMaxLength(CourseConsts.DurationInHoursMaxLength).IsRequired();
        builder.Property(c => c.TimeOfHolding).IsRequired();
        builder.Property(c => c.Difficulty).HasMaxLength(30).IsRequired();
        builder.Property(c => c.RegistrationDeadline).IsRequired();
        builder.Property(c => c.PriceInTomans).HasMaxLength(CourseConsts.PriceInTomansMaxLength).IsRequired();
        builder.Property(c => c.Description).HasMaxLength(CourseConsts.DescriptionMaxLength).IsRequired();
        builder.Property(c => c.CoverImage).HasMaxLength(CourseConsts.CoverImageMaxLength).IsRequired();
        builder.Property(c => c.CoverVideo).HasMaxLength(CourseConsts.CoverVideoMaxLength).IsRequired();
        builder.Property(c => c.Prerequisite).HasMaxLength(50);
        builder.Property(c => c.BusinessId).IsRequired();
        builder.HasIndex(c => c.BusinessId).IsUnique();

        builder.HasMany(c => c.OrderItems)
                .WithOne(oi => oi.Course)
                .HasForeignKey(oi => oi.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Category)
            .WithMany(s => s.Courses)
            .HasForeignKey(f => f.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
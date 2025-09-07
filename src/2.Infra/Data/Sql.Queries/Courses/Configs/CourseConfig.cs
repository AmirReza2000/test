using testi.Core.Resources.Entity;
using testi.Infra.Data.Sql.Queries.Courses.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace testi.Infra.Data.Sql.Queries.Courses.Configs;

public sealed class CourseConfig : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.Property(c => c.Title).HasMaxLength(CourseConsts.TitleMaxLength).IsUnicode().IsRequired();
        builder.Property(c => c.DurationInHours).HasMaxLength(CourseConsts.DurationInHoursMaxLength).IsRequired();
        builder.Property(c => c.TimeOfHolding).IsRequired();
        builder.Property(c => c.RegistrationDeadline).IsRequired();
        builder.Property(c => c.PriceInTomans).HasMaxLength(CourseConsts.PriceInTomansMaxLength).IsRequired();
        builder.Property(c => c.Description).HasMaxLength(CourseConsts.DescriptionMaxLength).IsRequired();
        builder.Property(c => c.CoverImage).HasMaxLength(CourseConsts.CoverImageMaxLength).IsRequired();
        builder.Property(c => c.CoverVideo).HasMaxLength(CourseConsts.CoverVideoMaxLength).IsRequired();
        builder.Property(c => c.BusinessId).IsRequired();
        builder.HasIndex(c => c.BusinessId).IsUnique();

        builder.HasMany(c => c.OrderItems)
                .WithOne(oi => oi.Course)
                .HasForeignKey(oi => oi.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.Teacher).WithMany(c => c.Courses).HasForeignKey(f => f.Id);
    }
}
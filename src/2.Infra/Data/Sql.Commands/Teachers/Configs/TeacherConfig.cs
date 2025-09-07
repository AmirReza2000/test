using testi.Core.Domain.Teachers.Entities;
using testi.Core.Resources.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace testi.Infra.Data.Sql.Commands.Teachers.Configs;

public sealed class TeacherConfig : IEntityTypeConfiguration<Teacher>
{
    public void Configure(EntityTypeBuilder<Teacher> builder)
    {
        builder.Property(c => c.FullName).HasMaxLength(TeacherConsts.FullNameMaxLength).IsRequired();
        builder.Property(c => c.Skill).HasMaxLength(TeacherConsts.SkillMaxLength).IsRequired();
        builder.Property(c => c.Descirption).HasMaxLength(TeacherConsts.DescriptionMaxLength).IsRequired();
        builder.Property(c => c.CoverImage).HasMaxLength(TeacherConsts.CoverImageMaxLength);

        builder
            .HasMany(t => t.Courses)
            .WithOne(c => c.Teacher)
            .HasForeignKey(c => c.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(c => c.BusinessId).IsRequired();
        builder.HasIndex(c => c.BusinessId).IsUnique();
    }
}
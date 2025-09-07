using testi.Core.Domain.Carts.Entities;
using testi.Core.Domain.Users.Entities;
using testi.Core.Resources.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace testi.Infra.Data.Sql.Commands.Users.Configs;

public sealed class UserConfig : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(c => c.BusinessId).IsRequired(false);

        builder.Property(x => x.PhoneNumber).HasMaxLength(15).IsUnicode(false).IsRequired();
        builder.Property(x => x.HashedOTP).HasMaxLength(64).IsUnicode(false);
        builder.Property(x => x.PhoneNumberConfirmed);
        builder.Property(x => x.HashedPassword).HasMaxLength(64).IsUnicode(false);
        builder.Property(x => x.Role).HasMaxLength(64).IsUnicode(false).IsRequired();
        builder.Property(x => x.IsLockout);
        builder.Property(x => x.LockoutEnd);
        builder.Property(x => x.LastLogin);
        builder.Property(x => x.FirstName).HasMaxLength(UserConsts.FirstNameMaxLength).IsUnicode().IsRequired();
        builder.Property(x => x.LastName).HasMaxLength(UserConsts.LastNameMaxLength).IsUnicode().IsRequired();

        builder.HasIndex(a => a.PhoneNumber).IsUnique();

        builder.HasMany(u => u.Orders)
                .WithOne(o => o.User)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(u => u.Cart)
               .WithOne(c => c.User)
               .HasForeignKey<Cart>(c => c.UserId)
               .OnDelete(DeleteBehavior.Cascade);

    }
}
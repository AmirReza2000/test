using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using testi.Core.Domain.Articles.Entities;
using testi.Core.Resources.Entity;

namespace testi.Infra.Data.Sql.Commands.Articles.Configs;

public sealed class ArticleConfig : IEntityTypeConfiguration<Article>
{
    public void Configure(EntityTypeBuilder<Article> builder)
    {
        builder.Property(c => c.Author).HasMaxLength(ArticleConsts.AuthorMaxLength).IsUnicode().IsRequired();
        builder.Property(c => c.Name).HasMaxLength(ArticleConsts.NameMaxLength).IsUnicode().IsRequired();
        builder.Property(c => c.Body).HasMaxLength(ArticleConsts.BodyMaxLength).IsUnicode().IsRequired();
        builder.Property(c => c.Image).HasMaxLength(ArticleConsts.ImageMaxLength).IsUnicode();
        builder.Property(c => c.BusinessId).IsRequired();
        builder.HasIndex(c => c.BusinessId).IsUnique();
    }
}
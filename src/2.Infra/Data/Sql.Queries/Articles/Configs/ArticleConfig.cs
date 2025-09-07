using testi.Core.Resources.Entity;
using testi.Infra.Data.Sql.Queries.Articles.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace testi.Infra.Data.Sql.Queries.Articles.Configs;

public sealed class ArticleConfig : IEntityTypeConfiguration<Article>
{
    public void Configure(EntityTypeBuilder<Article> builder)
    {
        builder.Property(c => c.Author).HasMaxLength(ArticleConsts.AuthorMaxLength).IsUnicode().IsRequired();
        builder.Property(c => c.Name).HasMaxLength(ArticleConsts.NameMaxLength).IsUnicode().IsRequired();
        builder.Property(c => c.Body).IsUnicode().IsRequired();
        builder.Property(c => c.Image).HasMaxLength(ArticleConsts.ImageMaxLength).IsUnicode();
        builder.Property(c => c.BusinessId).IsRequired();
        builder.HasIndex(c => c.BusinessId).IsUnique();
    }
}
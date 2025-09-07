using testi.Core.Contracts.Articles.Commands;
using testi.Core.Domain.Articles.Entities;
using testi.Infra.Data.Sql.Commands.Common;
using Zamin.Infra.Data.Sql.Commands;

namespace testi.Infra.Data.Sql.Commands.Articles;

public sealed class ArticleCommandRepository
    : BaseCommandRepository<Article, CommandDbContext, int>, IArticleCommandRepository
{
    public ArticleCommandRepository(CommandDbContext dbContext) : base(dbContext)
    {
    }
}
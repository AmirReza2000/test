using Zamin.Core.Contracts.Data.Commands;
using testi.Core.Domain.Articles.Entities;

namespace testi.Core.Contracts.Articles.Commands;

public interface IArticleCommandRepository : ICommandRepository<Article, int>
{
}
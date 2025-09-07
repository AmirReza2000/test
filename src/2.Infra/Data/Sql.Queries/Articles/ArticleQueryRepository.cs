using testi.Core.Contracts.Articles.Queries;
using testi.Core.RequestResponse.Articles.Queries.GetById;
using testi.Core.RequestResponse.Articles.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Articles.Queries.GetSelectList;
using testi.Infra.Data.Sql.Queries.Articles.Entities;
using testi.Infra.Data.Sql.Queries.Common;
using Microsoft.EntityFrameworkCore;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Infra.Data.Sql.Queries;

namespace testi.Infra.Data.Sql.Queries.Articles;

public class ArticleQueryRepository : BaseQueryRepository<QueryDbContext>, IArticleQueryRepository
{
    public ArticleQueryRepository(QueryDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<ArticleQr?> ExecuteAsync(ArticleGetByIdQuery query)
    {
        return await _dbContext.Set<Article>()
            .Where(Article => Article.Id == query.Id)
            .Select(Article => (ArticleQr)Article)
            .FirstOrDefaultAsync();
    }

    public async Task<List<ArticleSelectItemQr>> ExecuteAsync(ArticleGetSelectListQuery query)
    {
        return await _dbContext.Set<Article>().Select(Article => (ArticleSelectItemQr)Article).ToListAsync();
    }

    public async Task<PagedData<ArticleListItemQr>> ExecuteAsync(ArticleGetPagedFilterQuery query)
    {
        var filter = _dbContext.Set<Article>().AsQueryable();

        return await filter.ToPagedData(query, Article => (ArticleListItemQr)Article);
    }
}
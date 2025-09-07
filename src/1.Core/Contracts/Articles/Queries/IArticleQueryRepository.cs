using Zamin.Core.RequestResponse.Queries;
using testi.Core.RequestResponse.Articles.Queries.GetById;
using testi.Core.RequestResponse.Articles.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Articles.Queries.GetSelectList;

namespace testi.Core.Contracts.Articles.Queries;

public interface IArticleQueryRepository
{
    Task<ArticleQr?> ExecuteAsync(ArticleGetByIdQuery query);

    Task<List<ArticleSelectItemQr>> ExecuteAsync(ArticleGetSelectListQuery query);

    Task<PagedData<ArticleListItemQr>> ExecuteAsync(ArticleGetPagedFilterQuery query);
}
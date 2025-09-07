using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;
using testi.Core.Contracts.Articles.Queries;
using testi.Core.RequestResponse.Articles.Queries.GetPagedFilter;

namespace testi.Core.ApplicationService.Articles.Queries.GetPagedFilter;

public sealed class ArticleGetPagedFilterHandler : QueryHandler<ArticleGetPagedFilterQuery, PagedData<ArticleListItemQr>>
{
    private readonly IArticleQueryRepository _queryRepository;

    public ArticleGetPagedFilterHandler(ZaminServices zaminServices, IArticleQueryRepository queryRepository) 
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<PagedData<ArticleListItemQr>>> Handle(ArticleGetPagedFilterQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}
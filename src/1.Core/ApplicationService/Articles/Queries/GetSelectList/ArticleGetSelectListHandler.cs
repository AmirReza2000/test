using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;
using testi.Core.Contracts.Articles.Queries;
using testi.Core.RequestResponse.Articles.Queries.GetSelectList;

namespace testi.Core.ApplicationService.Articles.Queries.GetSelectList;

public sealed class ArticleGetSelectListHandler : QueryHandler<ArticleGetSelectListQuery, List<ArticleSelectItemQr>>
{
    private readonly IArticleQueryRepository _queryRepository;

    public ArticleGetSelectListHandler(ZaminServices zaminServices, IArticleQueryRepository queryRepository) 
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<List<ArticleSelectItemQr>>> Handle(ArticleGetSelectListQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}
using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;
using testi.Core.Contracts.Articles.Queries;
using testi.Core.RequestResponse.Articles.Queries.GetById;

namespace testi.Core.ApplicationService.Articles.Queries.GetById;

public sealed class ArticleGetByIdHandler : QueryHandler<ArticleGetByIdQuery, ArticleQr?>
{
    private readonly IArticleQueryRepository _queryRepository;

    public ArticleGetByIdHandler(ZaminServices zaminServices, IArticleQueryRepository queryRepository) 
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<ArticleQr?>> Handle(ArticleGetByIdQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}
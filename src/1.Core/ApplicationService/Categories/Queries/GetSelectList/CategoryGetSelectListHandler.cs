using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;
using testi.Core.Contracts.Categories.Queries;
using testi.Core.RequestResponse.Categories.Queries.GetSelectList;

namespace testi.Core.ApplicationService.Categories.Queries.GetSelectList;

public sealed class CategoryGetSelectListHandler : QueryHandler<CategoryGetSelectListQuery, List<CategorySelectItemQr>>
{
    private readonly ICategoryQueryRepository _queryRepository;

    public CategoryGetSelectListHandler(ZaminServices zaminServices, ICategoryQueryRepository queryRepository) 
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<List<CategorySelectItemQr>>> Handle(CategoryGetSelectListQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}
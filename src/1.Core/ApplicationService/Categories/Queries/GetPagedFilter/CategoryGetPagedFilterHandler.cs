using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;
using testi.Core.Contracts.Categories.Queries;
using testi.Core.RequestResponse.Categories.Queries.GetPagedFilter;

namespace testi.Core.ApplicationService.Categories.Queries.GetPagedFilter;

public sealed class CategoryGetPagedFilterHandler : QueryHandler<CategoryGetPagedFilterQuery, PagedData<CategoryListItemQr>>
{
    private readonly ICategoryQueryRepository _queryRepository;

    public CategoryGetPagedFilterHandler(ZaminServices zaminServices, ICategoryQueryRepository queryRepository) 
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<PagedData<CategoryListItemQr>>> Handle(CategoryGetPagedFilterQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}
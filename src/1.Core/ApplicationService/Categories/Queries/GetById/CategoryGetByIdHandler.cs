using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;
using testi.Core.Contracts.Categories.Queries;
using testi.Core.RequestResponse.Categories.Queries.GetById;

namespace testi.Core.ApplicationService.Categories.Queries.GetById;

public sealed class CategoryGetByIdHandler : QueryHandler<CategoryGetByIdQuery, CategoryQr?>
{
    private readonly ICategoryQueryRepository _queryRepository;

    public CategoryGetByIdHandler(ZaminServices zaminServices, ICategoryQueryRepository queryRepository) 
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<CategoryQr?>> Handle(CategoryGetByIdQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}
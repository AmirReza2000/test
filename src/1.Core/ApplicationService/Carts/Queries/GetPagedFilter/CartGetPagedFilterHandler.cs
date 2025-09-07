using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;
using testi.Core.Contracts.Carts.Queries;
using testi.Core.RequestResponse.Carts.Queries.GetPagedFilter;

namespace testi.Core.ApplicationService.Carts.Queries.GetPagedFilter;

public sealed class CartGetPagedFilterHandler : QueryHandler<CartGetPagedFilterQuery, PagedData<CartListItemQr>>
{
    private readonly ICartQueryRepository _queryRepository;

    public CartGetPagedFilterHandler(ZaminServices zaminServices, ICartQueryRepository queryRepository) 
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<PagedData<CartListItemQr>>> Handle(CartGetPagedFilterQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}
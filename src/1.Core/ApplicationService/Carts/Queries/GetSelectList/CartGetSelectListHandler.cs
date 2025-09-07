using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;
using testi.Core.Contracts.Carts.Queries;
using testi.Core.RequestResponse.Carts.Queries.GetSelectList;

namespace testi.Core.ApplicationService.Carts.Queries.GetSelectList;

public sealed class CartGetSelectListHandler : QueryHandler<CartGetSelectListQuery, List<CartSelectItemQr>>
{
    private readonly ICartQueryRepository _queryRepository;

    public CartGetSelectListHandler(ZaminServices zaminServices, ICartQueryRepository queryRepository) 
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<List<CartSelectItemQr>>> Handle(CartGetSelectListQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}
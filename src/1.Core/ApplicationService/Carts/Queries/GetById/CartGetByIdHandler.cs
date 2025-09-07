using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;
using testi.Core.Contracts.Carts.Queries;
using testi.Core.RequestResponse.Carts.Queries.GetById;

namespace testi.Core.ApplicationService.Carts.Queries.GetById;

public sealed class CartGetByIdHandler : QueryHandler<CartGetByIdQuery, CartQr?>
{
    private readonly ICartQueryRepository _queryRepository;

    public CartGetByIdHandler(ZaminServices zaminServices, ICartQueryRepository queryRepository) 
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<CartQr?>> Handle(CartGetByIdQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}
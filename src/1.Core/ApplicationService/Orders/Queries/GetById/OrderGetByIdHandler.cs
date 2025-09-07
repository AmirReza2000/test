using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;
using testi.Core.Contracts.Orders.Queries;
using testi.Core.RequestResponse.Orders.Queries.GetById;

namespace testi.Core.ApplicationService.Orders.Queries.GetById;

public sealed class OrderGetByIdHandler : QueryHandler<OrderGetByIdQuery, OrderQr?>
{
    private readonly IOrderQueryRepository _queryRepository;

    public OrderGetByIdHandler(ZaminServices zaminServices, IOrderQueryRepository queryRepository) 
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<OrderQr?>> Handle(OrderGetByIdQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}
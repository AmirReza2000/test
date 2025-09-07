using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;
using testi.Core.Contracts.Orders.Queries;
using testi.Core.RequestResponse.Orders.Queries.GetSelectList;

namespace testi.Core.ApplicationService.Orders.Queries.GetSelectList;

public sealed class OrderGetSelectListHandler : QueryHandler<OrderGetSelectListQuery, List<OrderSelectItemQr>>
{
    private readonly IOrderQueryRepository _queryRepository;

    public OrderGetSelectListHandler(ZaminServices zaminServices, IOrderQueryRepository queryRepository) 
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<List<OrderSelectItemQr>>> Handle(OrderGetSelectListQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}
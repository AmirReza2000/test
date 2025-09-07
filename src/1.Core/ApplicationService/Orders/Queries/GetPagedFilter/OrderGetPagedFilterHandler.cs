using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;
using testi.Core.Contracts.Orders.Queries;
using testi.Core.RequestResponse.Orders.Queries.GetPagedFilter;

namespace testi.Core.ApplicationService.Orders.Queries.GetPagedFilter;

public sealed class OrderGetPagedFilterHandler : QueryHandler<OrderGetPagedFilterQuery, PagedData<OrderListItemQr>>
{
    private readonly IOrderQueryRepository _queryRepository;

    public OrderGetPagedFilterHandler(ZaminServices zaminServices, IOrderQueryRepository queryRepository) 
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<PagedData<OrderListItemQr>>> Handle(OrderGetPagedFilterQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}
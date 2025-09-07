using testi.Core.RequestResponse.Orders.Queries.GetById;
using testi.Core.RequestResponse.Orders.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Orders.Queries.GetSelectList;
using Zamin.Core.RequestResponse.Queries;

namespace testi.Core.Contracts.Orders.Queries;

public interface IOrderQueryRepository
{
    Task<OrderQr?> ExecuteAsync(OrderGetByIdQuery query);

    Task<List<OrderSelectItemQr>> ExecuteAsync(OrderGetSelectListQuery query);

    Task<PagedData<OrderListItemQr>> ExecuteAsync(OrderGetPagedFilterQuery query);

    Task<bool> IsExistCourseInOrders(int courseId, int userId);
}
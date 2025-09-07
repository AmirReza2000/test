using testi.Core.Contracts.Orders.Queries;
using testi.Core.RequestResponse.Orders.Queries.GetById;
using testi.Core.RequestResponse.Orders.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Orders.Queries.GetSelectList;
using testi.Infra.Data.Sql.Queries.Common;
using testi.Infra.Data.Sql.Queries.Orders.Entities;
using Microsoft.EntityFrameworkCore;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Infra.Data.Sql.Queries;

namespace testi.Infra.Data.Sql.Queries.Orders;

public class OrderQueryRepository : BaseQueryRepository<QueryDbContext>, IOrderQueryRepository
{
    public OrderQueryRepository(QueryDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<OrderQr?> ExecuteAsync(OrderGetByIdQuery query)
    {
        return await _dbContext.Set<Order>()
            .Where(Order => Order.Id == query.Id)
            .Select(Order => (OrderQr)Order)
            .FirstOrDefaultAsync();
    }

    public async Task<List<OrderSelectItemQr>> ExecuteAsync(OrderGetSelectListQuery query)
    {
        return await _dbContext.Set<Order>().Select(Order => (OrderSelectItemQr)Order).ToListAsync();
    }

    public async Task<PagedData<OrderListItemQr>> ExecuteAsync(OrderGetPagedFilterQuery query)
    {
        var filter = _dbContext.Set<Order>().AsQueryable();

        return await filter.ToPagedData(query, Order => (OrderListItemQr)Order);
    }

    public async Task<bool> IsExistCourseInOrders(int courseId, int userId)
    {
        var result = await _dbContext.Set<OrderItem>().Include(a => a.Order)
            .Select(a => new { CourseId = a.CourseId, CreatedByUserId = a.CreatedByUserId, Order = a.Order })
            .Where(a => a.CourseId == courseId && a.CreatedByUserId == userId.ToString() && a.Order.IsOrderPaid == true).AnyAsync();

        return result;
    }
}
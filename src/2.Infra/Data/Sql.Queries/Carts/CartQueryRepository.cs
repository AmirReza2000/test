using testi.Core.Contracts.Carts.Queries;
using testi.Core.RequestResponse.Carts.Queries.GetById;
using testi.Core.RequestResponse.Carts.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Carts.Queries.GetSelectList;
using testi.Infra.Data.Sql.Queries.Carts.Entities;
using testi.Infra.Data.Sql.Queries.Common;
using Microsoft.EntityFrameworkCore;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Infra.Data.Sql.Queries;

namespace testi.Infra.Data.Sql.Queries.Carts;

public class CartQueryRepository : BaseQueryRepository<QueryDbContext>, ICartQueryRepository
{
    public CartQueryRepository(QueryDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<CartQr?> ExecuteAsync(CartGetByIdQuery query)
    {

        return
            await _dbContext.Set<Cart>()
            .Where(Cart => Cart.Id == query.Id).Include(a => a.Items).ThenInclude(a => a.Course).ThenInclude(a => a.Teacher)
            .Select(Cart => (CartQr)Cart)
            .FirstOrDefaultAsync();
    }

    public async Task<List<CartSelectItemQr>> ExecuteAsync(CartGetSelectListQuery query)
    {
        return await _dbContext.Set<Cart>().Select(Cart => (CartSelectItemQr)Cart).ToListAsync();
    }

    public async Task<PagedData<CartListItemQr>> ExecuteAsync(CartGetPagedFilterQuery query)
    {
        var filter = _dbContext.Set<Cart>().AsQueryable();

        return await filter.ToPagedData(query, Cart => (CartListItemQr)Cart);
    }
}
using testi.Core.Contracts.Carts.Commands;
using testi.Core.Domain.Carts.Entities;
using testi.Infra.Data.Sql.Commands.Common;
using Microsoft.EntityFrameworkCore;
using Zamin.Infra.Data.Sql.Commands;

namespace testi.Infra.Data.Sql.Commands.Carts;

public sealed class CartCommandRepository
    : BaseCommandRepository<Cart, CommandDbContext, int>, ICartCommandRepository
{
    public CartCommandRepository(CommandDbContext dbContext) : base(dbContext)
    {
    }

    public Task<Cart?> GetByUserIdAsync(int userId)
    {
        var cart = _dbContext.Set<Cart>()
            .Where(cart => cart.UserId == userId).Include(a => a.Items).FirstOrDefaultAsync();
        return cart;
    }

    public async Task DeleteItemAsync(int id, int userId)
    {
        await _dbContext.CartItems.Where(a => a.Id == id && a.Cart.UserId == userId).ExecuteDeleteAsync();
    }
}
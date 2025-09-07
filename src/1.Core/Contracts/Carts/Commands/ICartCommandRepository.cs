using testi.Core.Domain.Carts.Entities;
using Zamin.Core.Contracts.Data.Commands;

namespace testi.Core.Contracts.Carts.Commands;

public interface ICartCommandRepository : ICommandRepository<Cart, int>
{
    Task<Cart?> GetByUserIdAsync(int userId);
    Task DeleteItemAsync(int id, int userId);
}
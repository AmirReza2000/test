using Zamin.Core.Contracts.Data.Commands;
using testi.Core.Domain.Orders.Entities;

namespace testi.Core.Contracts.Orders.Commands;

public interface IOrderCommandRepository : ICommandRepository<Order, int>
{
}
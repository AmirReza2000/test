using testi.Core.Contracts.Orders.Commands;
using testi.Core.Domain.Orders.Entities;
using testi.Infra.Data.Sql.Commands.Common;
using Zamin.Infra.Data.Sql.Commands;

namespace testi.Infra.Data.Sql.Commands.Orders;

public sealed class OrderCommandRepository
    : BaseCommandRepository<Order, CommandDbContext, int>, IOrderCommandRepository
{
    public OrderCommandRepository(CommandDbContext dbContext) : base(dbContext)
    {
    }
}
using testi.Core.Domain.Orders.Parameters;
using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Orders.Commands.Create;

public sealed class OrderCreateCommand : ICommand<int>
{
    public Guid BusinessId { get; set; }

    public OrderCreateParameter ToParameter() => new(null, true, 1);
}
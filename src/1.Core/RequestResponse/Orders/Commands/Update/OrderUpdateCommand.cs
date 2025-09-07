using Zamin.Core.RequestResponse.Commands;
using testi.Core.Domain.Orders.Parameters;

namespace testi.Core.RequestResponse.Orders.Commands.Update;

public sealed class OrderUpdateCommand : ICommand
{
    public int Id { get; set; }

    public OrderUpdateParameter ToParameter() => new();
}
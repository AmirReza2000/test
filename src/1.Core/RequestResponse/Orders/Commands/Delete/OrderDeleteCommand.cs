using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Orders.Commands.Delete;

public sealed class OrderDeleteCommand : ICommand
{
    public int Id { get; set; }
}
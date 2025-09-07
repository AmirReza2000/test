using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Carts.Commands.Delete;

public sealed class CartItemDeleteCommand : ICommand
{
    public int Id { get; set; }
}
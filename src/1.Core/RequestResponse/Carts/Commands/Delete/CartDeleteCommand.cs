using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Carts.Commands.Delete;

public sealed class CartDeleteCommand : ICommand
{
    public int Id { get; set; }
}
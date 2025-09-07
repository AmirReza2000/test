using Zamin.Core.RequestResponse.Commands;
using testi.Core.Domain.Carts.Parameters;

namespace testi.Core.RequestResponse.Carts.Commands.Update;

public sealed class CartUpdateCommand : ICommand
{
    public int Id { get; set; }

    public CartUpdateParameter ToParameter() => new();
}
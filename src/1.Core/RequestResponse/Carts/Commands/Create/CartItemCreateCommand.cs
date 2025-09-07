using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Carts.Commands.Create;

public sealed class CartItemCreateCommand : ICommand<int>
{
    public int CourseId { get; set; }
}
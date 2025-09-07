using Zamin.Core.RequestResponse.Queries;

namespace testi.Core.RequestResponse.Carts.Queries.GetById;

public sealed class CartGetByIdQuery : IQuery<CartQr?>
{
    public int Id { get; set; }
}
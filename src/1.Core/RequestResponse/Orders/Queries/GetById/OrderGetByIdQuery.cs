using Zamin.Core.RequestResponse.Queries;

namespace testi.Core.RequestResponse.Orders.Queries.GetById;

public sealed class OrderGetByIdQuery : IQuery<OrderQr?>
{
    public int Id { get; set; }
}
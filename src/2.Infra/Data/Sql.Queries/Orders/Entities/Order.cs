using testi.Core.RequestResponse.Orders.Queries.GetById;
using testi.Core.RequestResponse.Orders.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Orders.Queries.GetSelectList;
using testi.Infra.Data.Sql.Queries.Users.Entities;

namespace testi.Infra.Data.Sql.Queries.Orders.Entities;

public sealed class Order
{
    public int Id { get; set; }
    public Guid BusinessId { get; set; }
    public string? RefId { get; set; }
    public bool IsOrderPaid { get; set; }
    public bool HasAdminNotified { get; set; }
    public int UserId { get; set; }
    public DateTime? CreatedDateTime { get; set; }
    public string? ModifiedByUserId { get; set; }
    public DateTime? ModifiedDateTime { get; set; }
    public User User { get; set; }
    public IList<OrderItem> OrderItems { get; set; }

    public static explicit operator OrderQr(Order entity) => new()
    {
        Id = entity.Id
    };

    public static explicit operator OrderSelectItemQr(Order entity) => new()
    {
        Id = entity.Id
    };

    public static explicit operator OrderListItemQr(Order entity) => new()
    {
        Id = entity.Id
    };
}

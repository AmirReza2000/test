using testi.Core.RequestResponse.Carts.Queries.GetById;
using testi.Core.RequestResponse.Carts.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Carts.Queries.GetSelectList;
using testi.Core.RequestResponse.Courses.Queries.GetById;

namespace testi.Infra.Data.Sql.Queries.Carts.Entities;

public sealed class Cart
{
    public int Id { get; set; }
    public Guid BusinessId { get; set; }

    public string? CreatedByUserId { get; set; }
    public DateTime? CreatedDateTime { get; set; }
    public string? ModifiedByUserId { get; set; }
    public DateTime? ModifiedDateTime { get; set; }
    public IList<CartItem> Items { get; set; }
    public static explicit operator CartQr(Cart entity) => new()
    {
        Id = entity.Id,
        CreatedByUserId = entity.CreatedByUserId,
        CreatedDateTime = entity.CreatedDateTime,
        ModifiedByUserId = entity.ModifiedByUserId,
        ModifiedDateTime = entity.ModifiedDateTime,
        Items = entity.Items.Select(cartItem => new CartItemQr
        {
            Id = cartItem.Id,
            Course = (CourseQr)cartItem.Course,
        }).ToList(),
    };

    public static explicit operator CartSelectItemQr(Cart entity) => new()
    {
        Id = entity.Id
    };

    public static explicit operator CartListItemQr(Cart entity) => new()
    {
        Id = entity.Id
    };
}

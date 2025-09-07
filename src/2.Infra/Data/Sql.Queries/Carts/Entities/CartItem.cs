using testi.Core.RequestResponse.Carts.Queries.GetById;
using testi.Core.RequestResponse.Courses.Queries.GetById;
using testi.Infra.Data.Sql.Queries.Courses.Entities;

namespace testi.Infra.Data.Sql.Queries.Carts.Entities;

public class CartItem
{
    #region Properties
    public int Id { get; set; }
    public Guid BusinessId { get; set; }
    public int CartId { get; set; }
    public int CourseId { get; set; }
    public string? CreatedByUserId { get; set; }
    public DateTime? CreatedDateTime { get; set; }
    public string? ModifiedByUserId { get; set; }
    public DateTime? ModifiedDateTime { get; set; }
    // Navigation properties
    public Cart? Cart { get; private set; }
    public Course? Course { get; private set; }
    #endregion
    public static explicit operator CartItemQr(CartItem entity) => new()
    {
        Id = entity.Id,
        CreatedByUserId = entity.CreatedByUserId,
        CreatedDateTime = entity.CreatedDateTime,
        ModifiedByUserId = entity.ModifiedByUserId,
        ModifiedDateTime = entity.ModifiedDateTime,
        Course = (CourseQr)entity.Course,
    };

}

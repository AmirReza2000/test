using testi.Core.RequestResponse.Courses.Queries.GetById;

namespace testi.Core.RequestResponse.Carts.Queries.GetById;

//public sealed class CartItemsQr
//{
//    public IList<CartItemQr> CartItems { get; set; }
//}
public sealed class CartItemQr
{
    public int Id { get; set; }
    public string? CreatedByUserId { get; set; }
    public DateTime? CreatedDateTime { get; set; }
    public string? ModifiedByUserId { get; set; }
    public DateTime? ModifiedDateTime { get; set; }
    public CourseQr? Course { get; set; }
}

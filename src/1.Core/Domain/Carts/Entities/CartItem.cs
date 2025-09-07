using testi.Core.Domain.Carts.Parameters;
using testi.Core.Domain.Courses.Entities;
using Zamin.Core.Domain.Entities;

namespace testi.Core.Domain.Carts.Entities;

public class CartItem : Entity<int>
{
    #region Properties
    public int CartId { get; set; }
    public int CourseId { get; set; }

    // Navigation properties
    public Cart Cart { get; private set; }
    public Course Course { get; private set; }
    #endregion

    #region Constructors
    private CartItem()
    {

    }
    public CartItem(CartItemCreateParameter parameter)
    {
        CartId = parameter.CartId;
        CourseId = parameter.CourseId;
    }
    #endregion

    #region Commands
    #endregion
}

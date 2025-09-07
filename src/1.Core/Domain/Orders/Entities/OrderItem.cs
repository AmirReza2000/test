using testi.Core.Domain.Courses.Entities;
using testi.Core.Domain.Orders.Parameters;
using Zamin.Core.Domain.Entities;

namespace testi.Core.Domain.Orders.Entities;

public sealed class OrderItem : Entity<int>
{
    #region Properties
    public int OrderId { get; set; }
    public int CourseId { get; set; }
    public decimal PriceAtPurchase { get; set; }

    public Order? Order { get; private set; }
    public Course? Course { get; private set; }
    #endregion

    #region Constructors
    private OrderItem()
    {

    }
    public OrderItem(OrderItemCreateParameter parameter)
    {
        OrderId = parameter.OrderId;
        CourseId = parameter.CourseId;
        PriceAtPurchase = parameter.PriceAtPurchase;
    }
    #endregion

    #region Commands
    public void Update(OrderUpdateParameter parameter)
    {
    }

    public void Delete()
    {
    }
    #endregion
}

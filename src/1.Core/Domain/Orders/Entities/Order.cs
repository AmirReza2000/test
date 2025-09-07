using testi.Core.Domain.Orders.Events;
using testi.Core.Domain.Orders.Parameters;
using testi.Core.Domain.Users.Entities;
using Zamin.Core.Domain.Entities;

namespace testi.Core.Domain.Orders.Entities;

public class Order : AggregateRoot<int>
{
    #region Properties
    public string? RefId { get; set; }
    public bool HasAdminNotified { get; set; }
    public int UserId { get; set; }
    public bool IsOrderPaid { get; set; }
    public User User { get; set; }
    public IReadOnlyList<OrderItem> Items => _items.ToList();
    private List<OrderItem> _items = new();
    #endregion

    #region Constructors
    private Order()
    {

    }
    public Order(OrderCreateParameter parameter)
    {
        string? RefId = parameter.RefId;
        bool HasAdminNotified = parameter.HasAdminNotified;
        int UserId = parameter.UserId;
    }
    #endregion

    #region Commands
    public void Update(OrderUpdateParameter parameter)
    {
        AddEvent(new OrderUpdated(BusinessId.Value));
    }

    public void Delete()
    {
        AddEvent(new OrderDeleted(BusinessId.Value));
    }

    public void AddItem(OrderItem item)
    {
        if (!Items.Any(a => a.CourseId == item.CourseId))
            _items.Add(item);
    }
    #endregion
}
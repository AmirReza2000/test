using testi.Core.Domain.Carts.Events;
using testi.Core.Domain.Carts.Parameters;
using testi.Core.Domain.Users.Entities;
using Zamin.Core.Domain.Entities;

namespace testi.Core.Domain.Carts.Entities;

public class Cart : AggregateRoot<int>
{
    #region Properties
    public bool IsCompleted { get; set; }
    public int UserId { get; set; }

    public User User { get; set; }
    public IReadOnlyList<CartItem> Items => _items.ToList();
    private List<CartItem> _items = new();
    #endregion

    #region Constructors
    private Cart()
    {

    }
    public Cart(CartCreateParameter parameter)
    {
        UserId = parameter.UserId;
    }
    #endregion

    #region Commands
    public void Update(CartUpdateParameter parameter)
    {
        AddEvent(new CartUpdated(BusinessId.Value));
    }

    public void Delete()
    {
        AddEvent(new CartDeleted(BusinessId.Value));
    }

    public void AddItem(CartItem item)
    {
        _items.Add(item);
    }
    #endregion
}
using testi.Infra.Data.Sql.Queries.Courses.Entities;

namespace testi.Infra.Data.Sql.Queries.Orders.Entities;

public sealed class OrderItem
{
    public int Id { get; set; }
    public Guid BusinessId { get; set; }
    public int OrderId { get; set; }
    public int CourseId { get; set; }
    public decimal PriceAtPurchase { get; set; }
    public string? CreatedByUserId { get; set; }
    public DateTime? CreatedDateTime { get; set; }
    public string? ModifiedByUserId { get; set; }
    public DateTime? ModifiedDateTime { get; set; }
    public Order Order { get; set; }
    public Course Course { get; set; }

}

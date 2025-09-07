namespace testi.Core.Domain.Orders.Parameters;

public sealed record class OrderItemCreateParameter
    (
    int OrderId,
    int CourseId,
    decimal PriceAtPurchase
    );
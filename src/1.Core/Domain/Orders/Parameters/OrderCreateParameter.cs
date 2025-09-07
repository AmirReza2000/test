namespace testi.Core.Domain.Orders.Parameters;

public sealed record class OrderCreateParameter
    (
    string? RefId,
    bool HasAdminNotified,
    int UserId
    );
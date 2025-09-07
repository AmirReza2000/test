using Zamin.Core.Domain.Events;

namespace testi.Core.Domain.Orders.Events;

public sealed record OrderUpdated(Guid BusinessId) : IDomainEvent;
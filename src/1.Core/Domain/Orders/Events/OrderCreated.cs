using Zamin.Core.Domain.Events;

namespace testi.Core.Domain.Orders.Events;

public sealed record OrderCreated(Guid BusinessId) : IDomainEvent;
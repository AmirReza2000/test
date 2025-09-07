using Zamin.Core.Domain.Events;

namespace testi.Core.Domain.Orders.Events;

public sealed record OrderDeleted(Guid BusinessId) : IDomainEvent;
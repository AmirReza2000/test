using Zamin.Core.Domain.Events;

namespace testi.Core.Domain.Carts.Events;

public sealed record CartDeleted(Guid BusinessId) : IDomainEvent;
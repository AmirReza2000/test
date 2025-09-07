using Zamin.Core.Domain.Events;

namespace testi.Core.Domain.Categories.Events;

public sealed record CategoryDeleted(Guid BusinessId) : IDomainEvent;
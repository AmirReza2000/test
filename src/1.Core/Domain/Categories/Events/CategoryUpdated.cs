using Zamin.Core.Domain.Events;

namespace testi.Core.Domain.Categories.Events;

public sealed record CategoryUpdated(Guid BusinessId) : IDomainEvent;
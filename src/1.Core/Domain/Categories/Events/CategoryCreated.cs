using Zamin.Core.Domain.Events;

namespace testi.Core.Domain.Categories.Events;

public sealed record CategoryCreated(Guid BusinessId) : IDomainEvent;
using Zamin.Core.Domain.Events;

namespace testi.Core.Domain.Users.Events;

public sealed record UserDeleted(Guid BusinessId) : IDomainEvent;
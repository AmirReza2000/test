using Zamin.Core.Domain.Events;

namespace testi.Core.Domain.Users.Events;

public sealed record UserCreated(Guid BusinessId,
    string Username) : IDomainEvent;
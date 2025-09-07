using Zamin.Core.Domain.Events;

namespace testi.Core.Domain.Users.Events;

public sealed record UserPasswordChanged(Guid BusinessId,
    string HashedPassword) : IDomainEvent;
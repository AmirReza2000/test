using Zamin.Core.Domain.Events;

namespace testi.Core.Domain.Users.Events;

public sealed record UserLockouted(string username,
    DateTime lockoutEndDate) : IDomainEvent;
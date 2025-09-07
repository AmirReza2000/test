using Zamin.Core.Domain.Events;

namespace testi.Core.Domain.Users.Events;

public sealed record UserUpdated(Guid BusinessId,
    string Username,
    string PhoneNumber,
    string Email,
    string HashedPassword,
    string ProfilePictures) : IDomainEvent;
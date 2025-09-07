using Zamin.Core.Domain.Events;

namespace testi.Core.Domain.Users.Events
{
    public sealed record UserUpdatedInfo(Guid BusinessId,
    string FirstName,
    string LastName,
    string PhoneNumber
    ) : IDomainEvent;
}

using Zamin.Core.Domain.Events;

namespace testi.Core.Domain.Users.Events
{
    public sealed record UserUpdatedAccount(Guid BusinessId,
   string HashPassword) : IDomainEvent;
}

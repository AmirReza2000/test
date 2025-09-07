using testi.Core.Domain.Users.Entities;
using Zamin.Core.Contracts.Data.Commands;

namespace testi.Core.Contracts.Users.Commands;

public interface IUserCommandRepository : ICommandRepository<User, int>
{
    public Task<User?> GetByPhoneNumberAsync(string phoneNumber);

}
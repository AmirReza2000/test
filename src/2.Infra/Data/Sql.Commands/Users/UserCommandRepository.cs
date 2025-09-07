using testi.Core.Contracts.Users.Commands;
using testi.Core.Domain.Users.Entities;
using testi.Infra.Data.Sql.Commands.Common;
using Microsoft.EntityFrameworkCore;
using Zamin.Infra.Data.Sql.Commands;

namespace testi.Infra.Data.Sql.Commands.Users;

public sealed class UserCommandRepository
    : BaseCommandRepository<User, CommandDbContext, int>, IUserCommandRepository
{
    public UserCommandRepository(CommandDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<User?> GetByPhoneNumberAsync(string phoneNumber)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(p => p.PhoneNumber == phoneNumber);
        return user;
    }
}
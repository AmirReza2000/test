using testi.Core.Domain.Users.Entities;
using testi.Core.Domain.Users.ValueObjects;
using testi.Infra.Data.Sql.Commands.Common;
using Microsoft.EntityFrameworkCore;

namespace testi.Infra.Data.Sql.Commands.Users.SeedBuilders;

public class DefaultUsersBuilder
{
    private readonly CommandDbContext _context;
    private readonly List<User> users;

    public DefaultUsersBuilder(CommandDbContext context)
    {
        _context = context;

        users = new List<User>
            {
                User.Create(emailAddress:"amirrezabarkhordaribusiness@gmail.com"    ,firstName:"Amir"          ,lastName:"barkhordari", phoneNumber:"09903333615",
                role:eRole.Administrator.ToString() ),

                User.Create(emailAddress:"aryi@gmail.com"    ,firstName:"Kasra",lastName:"Kasra", phoneNumber:"09129581868",
                role:eRole.Administrator.ToString() ),


            };
    }

    public void Create()
    {
        var insertedUsers = _context.Users.AsNoTracking().ToList();

        var newUsers = users.Where(x => insertedUsers.Any(i => i.PhoneNumber == x.PhoneNumber) is false);

        _context.Users.AddRange(newUsers);
        _context.SaveChanges();


    }
}

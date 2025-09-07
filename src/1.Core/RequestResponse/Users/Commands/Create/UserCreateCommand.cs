using testi.Core.Domain.Users.ValueObjects;
using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Users.Commands.Create;

public sealed class UserCreateCommand : ICommand<int>
{
    public string Username{ get; set; }

    public string Password { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }
}
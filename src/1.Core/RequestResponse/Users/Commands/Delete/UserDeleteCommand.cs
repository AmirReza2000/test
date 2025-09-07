using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Users.Commands.Delete;

public sealed class UserDeleteCommand : ICommand
{
    public int Id { get; set; }
}
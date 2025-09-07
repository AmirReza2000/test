using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Users.Commands.Update;

public sealed class UserUpdateCommand : ICommand
{
    public string PhoneNumber { get; set; }
    public string EmailAddress { get; set; }
}
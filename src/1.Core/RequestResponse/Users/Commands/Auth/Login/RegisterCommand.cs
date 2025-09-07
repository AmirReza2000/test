
using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Users.Commands.Auth.Login;

public class RegisterCommand : ICommand<int>
{
    public string EmailAddress { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string PhoneNumber { get; set; }

}

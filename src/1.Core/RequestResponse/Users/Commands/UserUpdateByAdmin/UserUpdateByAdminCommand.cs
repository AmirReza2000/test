using testi.Core.Domain.Users.ValueObjects;
using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Users.Commands.UserUpdateByAdmin;

public sealed class UserUpdateByAdminCommand : ICommand
{
    public int UserId { get; set; }
    public string PhoneNumber { get; set; }
    public string EmailAddress { get; set; }
    public eRole Role { get; set; }

}

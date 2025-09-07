using Zamin.Core.RequestResponse.Commands;
using Zamin.Core.RequestResponse.Endpoints;

namespace testi.Core.RequestResponse.Users.Commands.InactiveUser;

public class UserLockCommand : ICommand, IWebRequest
{
    public int Id { get; set; }
    public bool IsLocked { get; set; }

    public string Path => "/users/{id}/lock";
}

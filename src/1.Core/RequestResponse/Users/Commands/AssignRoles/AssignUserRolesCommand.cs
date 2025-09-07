using Zamin.Core.RequestResponse.Commands;
using Zamin.Core.RequestResponse.Endpoints;

namespace testi.Core.RequestResponse.Users.Commands.AssignRoles;

public class AssignUserRolesCommand : ICommand<int>, IWebRequest
{
    public int UserId { get; set; }
    public int[]? RoleIds { get; set; }

    public string Path => "/users/{id}/roles";
}

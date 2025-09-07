using testi.Core.Domain.Users.ValueObjects;
using testi.Core.RequestResponse.Users.Commands.Update;
using testi.Core.RequestResponse.Users.Commands.UserUpdateByAdmin;
using testi.Core.RequestResponse.Users.Queries.GerDashboardData;
using testi.Core.RequestResponse.Users.Queries.GetById;
using testi.Core.RequestResponse.Users.Queries.GetCurrentUser;
using testi.Core.RequestResponse.Users.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Users.Queries.UserIsExists;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zamin.Core.RequestResponse.Queries;
using Zamin.EndPoints.Web.Controllers;

namespace testi.Endpoints.API.Users;

[Route("api/[controller]")]

public sealed class UserController : BaseController
{
    #region Commands

    [HttpPut("Update")]
    [Authorize]
    public async Task<IActionResult> UpdateUser([FromBody] UserUpdateCommand command)
        => await Edit(command);

    [HttpPut("UpdateByAdmin")]
    [Authorize(Roles = Role.Administrator)]
    public async Task<IActionResult> UserUpdateByAdmin([FromBody] UserUpdateByAdminCommand command)
      => await Edit(command);

    #endregion

    #region Queries
    [HttpGet("GetById")]
    [Authorize(Roles = Role.Administrator)]
    public async Task<IActionResult> GetUserById([FromQuery] UserGetByIdQuery query)
        => await Query<UserGetByIdQuery, UserQr?>(query);

    [HttpGet("GetPagedFilter")]
    [Authorize(Roles = Role.Administrator)]

    public async Task<IActionResult> GetUserPagedFilter([FromQuery] UserGetPagedFilterQuery query)
        => await Query<UserGetPagedFilterQuery, PagedData<UserListItemQr>>(query);

    [HttpGet("UserIsExists")]
    [Authorize(Roles = Role.Administrator)]
    public async Task<IActionResult> UserIsExists([FromQuery] UserIsExistsQuery query)
        => await Query<UserIsExistsQuery, bool>(query);

    [HttpGet("GetCurrentUser")]
    [Authorize]
    public async Task<IActionResult> GetCurrentUser([FromQuery] CurrentUserGetQuery query)
      => await Query<CurrentUserGetQuery, CurrentUserQr?>(query);

    [HttpGet("GetDashboardData")]
    [Authorize(Roles = Role.Administrator)]
    public async Task<IActionResult> GetDashboardData([FromQuery] GetDashboardDataQuery query)
        => await Query<GetDashboardDataQuery, DashboardDataQr>(query);
    #endregion
}
using testi.Core.Domain.Users.ValueObjects;
using testi.Core.RequestResponse.Teachers.Commands.Create;
using testi.Core.RequestResponse.Teachers.Commands.Delete;
using testi.Core.RequestResponse.Teachers.Commands.Update;
using testi.Core.RequestResponse.Teachers.Queries.GetById;
using testi.Core.RequestResponse.Teachers.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Teachers.Queries.GetSelectList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zamin.Core.RequestResponse.Queries;
using Zamin.EndPoints.Web.Controllers;

namespace testi.Endpoints.API.Teachers;

[Route("api/[controller]")]
public sealed class TeacherController : BaseController
{

    #region Commands
    [HttpPost("Create")]
    [Authorize(Roles = Role.Administrator)]
    public async Task<IActionResult> CreateTeacher([FromBody] TeacherCreateCommand command)
        => await Create<TeacherCreateCommand, int>(command);

    [HttpPut("Update")]
    [Authorize(Roles = Role.Administrator)]
    public async Task<IActionResult> UpdateTeacher([FromBody] TeacherUpdateCommand command)
        => await Edit(command);

    [HttpDelete("Delete")]
    [Authorize(Roles = Role.Administrator)]
    public async Task<IActionResult> DeleteTeacher([FromBody] TeacherDeleteCommand command)
        => await Delete(command);
    #endregion

    #region Queries
    [HttpGet("GetById")]
    public async Task<IActionResult> GetTeacherById([FromQuery] TeacherGetByIdQuery query)
        => await Query<TeacherGetByIdQuery, TeacherQr?>(query);

    [HttpGet("GetSelectList")]
    public async Task<IActionResult> GetTeacherSelectList([FromQuery] TeacherGetSelectListQuery query)
        => await Query<TeacherGetSelectListQuery, List<TeacherSelectItemQr>>(query);

    [HttpGet("GetPagedFilter")]
    public async Task<IActionResult> GetTeacherPagedFilter([FromQuery] TeacherGetPagedFilterQuery query)
        => await Query<TeacherGetPagedFilterQuery, PagedData<TeacherListItemQr>>(query);
    #endregion
}
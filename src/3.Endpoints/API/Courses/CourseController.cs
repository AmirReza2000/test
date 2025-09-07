using testi.Core.Domain.Users.ValueObjects;
using testi.Core.RequestResponse.Courses.Commands.Create;
using testi.Core.RequestResponse.Courses.Commands.Delete;
using testi.Core.RequestResponse.Courses.Commands.Update;
using testi.Core.RequestResponse.Courses.Queries.GetById;
using testi.Core.RequestResponse.Courses.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Courses.Queries.GetSelectList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zamin.Core.RequestResponse.Queries;
using Zamin.EndPoints.Web.Controllers;

namespace testi.Endpoints.API.Courses;

[Route("api/[controller]")]

public sealed class CourseController : BaseController
{
    #region Commands
    [HttpPost("Create")]
    [Authorize(Roles = Role.Administrator)]
    public async Task<IActionResult> CreateCourse([FromBody] CourseCreateCommand command)
        => await Create<CourseCreateCommand, int>(command);

    [HttpPut("Update")]
    [Authorize(Roles = Role.Administrator)]
    public async Task<IActionResult> UpdateCourse([FromBody] CourseUpdateCommand command)
        => await Edit(command);

    [HttpDelete("Delete")]
    [Authorize(Roles = Role.Administrator)]
    public async Task<IActionResult> DeleteCourse([FromBody] CourseDeleteCommand command)
        => await Delete(command);
    #endregion

    #region Queries
    [HttpGet("GetById")]
    public async Task<IActionResult> GetCourseById([FromQuery] CourseGetByIdQuery query)
        => await Query<CourseGetByIdQuery, CourseQr?>(query);

    [HttpGet("GetSelectList")]
    public async Task<IActionResult> GetCourseSelectList([FromQuery] CourseGetSelectListQuery query)
        => await Query<CourseGetSelectListQuery, List<CourseSelectItemQr>>(query);

    [HttpGet("GetPagedFilter")]
    public async Task<IActionResult> GetCoursePagedFilter([FromQuery] CourseGetPagedFilterQuery query)
        => await Query<CourseGetPagedFilterQuery, PagedData<CourseListItemQr>>(query);
    #endregion
}
using testi.Core.Domain.Users.ValueObjects;
using testi.Core.RequestResponse.Categories.Commands.Create;
using testi.Core.RequestResponse.Categories.Commands.Delete;
using testi.Core.RequestResponse.Categories.Commands.Update;
using testi.Core.RequestResponse.Categories.Queries.GetById;
using testi.Core.RequestResponse.Categories.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Categories.Queries.GetSelectList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zamin.Core.RequestResponse.Queries;
using Zamin.EndPoints.Web.Controllers;

namespace testi.Endpoints.API.Categories;

[Route("api/[controller]")]

public sealed class CategoryController : BaseController
{
    #region Commands
    [HttpPost("Create")]
    [Authorize(Roles = Role.Administrator)]
    public async Task<IActionResult> CreateCategory([FromBody] CategoryCreateCommand command)
        => await Create<CategoryCreateCommand, int>(command);

    [HttpPut("Update")]
    [Authorize(Roles = Role.Administrator)]
    public async Task<IActionResult> UpdateCategory([FromBody] CategoryUpdateCommand command)
        => await Edit(command);

    [HttpDelete("Delete")]
    [Authorize(Roles = Role.Administrator)]
    public async Task<IActionResult> DeleteCategory([FromBody] CategoryDeleteCommand command)
        => await Delete(command);
    #endregion

    #region Queries
    [HttpGet("GetById")]
    public async Task<IActionResult> GetCategoryById([FromQuery] CategoryGetByIdQuery query)
        => await Query<CategoryGetByIdQuery, CategoryQr?>(query);

    [HttpGet("GetSelectList")]
    public async Task<IActionResult> GetCategorySelectList([FromQuery] CategoryGetSelectListQuery query)
        => await Query<CategoryGetSelectListQuery, List<CategorySelectItemQr>>(query);

    [HttpGet("GetPagedFilter")]
    public async Task<IActionResult> GetCategoryPagedFilter([FromQuery] CategoryGetPagedFilterQuery query)
        => await Query<CategoryGetPagedFilterQuery, PagedData<CategoryListItemQr>>(query);
    #endregion
}
using testi.Core.Domain.Users.ValueObjects;
using testi.Core.RequestResponse.Articles.Commands.Create;
using testi.Core.RequestResponse.Articles.Commands.Delete;
using testi.Core.RequestResponse.Articles.Commands.Update;
using testi.Core.RequestResponse.Articles.Queries.GetById;
using testi.Core.RequestResponse.Articles.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Articles.Queries.GetSelectList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zamin.Core.RequestResponse.Queries;
using Zamin.EndPoints.Web.Controllers;

namespace testi.Endpoints.API.Articles;

[Route("api/[controller]")]

public sealed class ArticleController : BaseController
{
    #region Commands
    [HttpPost("Create")]
    [Authorize(Roles = Role.Administrator)]
    public async Task<IActionResult> CreateArticle([FromBody] ArticleCreateCommand command)
        => await Create<ArticleCreateCommand, int>(command);

    [HttpPut("Update")]
    [Authorize(Roles = Role.Administrator)]
    public async Task<IActionResult> UpdateArticle([FromBody] ArticleUpdateCommand command)
        => await Edit(command);

    [HttpDelete("Delete")]
    [Authorize(Roles = Role.Administrator)]
    public async Task<IActionResult> DeleteArticle([FromBody] ArticleDeleteCommand command)
        => await Delete(command);
    #endregion

    #region Queries
    [HttpGet("GetById")]
    public async Task<IActionResult> GetArticleById([FromQuery] ArticleGetByIdQuery query)
        => await Query<ArticleGetByIdQuery, ArticleQr?>(query);

    [HttpGet("GetSelectList")]
    public async Task<IActionResult> GetArticleSelectList([FromQuery] ArticleGetSelectListQuery query)
        => await Query<ArticleGetSelectListQuery, List<ArticleSelectItemQr>>(query);

    [HttpGet("GetPagedFilter")]
    public async Task<IActionResult> GetArticlePagedFilter([FromQuery] ArticleGetPagedFilterQuery query)
        => await Query<ArticleGetPagedFilterQuery, PagedData<ArticleListItemQr>>(query);
    #endregion
}
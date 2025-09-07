using Microsoft.AspNetCore.Mvc;
using Zamin.Core.RequestResponse.Queries;
using Zamin.EndPoints.Web.Controllers;
using testi.Core.RequestResponse.Orders.Commands.Create;
using testi.Core.RequestResponse.Orders.Commands.Delete;
using testi.Core.RequestResponse.Orders.Commands.Update;
using testi.Core.RequestResponse.Orders.Queries.GetById;
using testi.Core.RequestResponse.Orders.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Orders.Queries.GetSelectList;

namespace testi.Endpoints.API.Orders;

[Route("api/[controller]")]

public sealed class OrderController : BaseController
{
    #region Commands
    [HttpPost("Create")]
    public async Task<IActionResult> CreateOrder([FromBody] OrderCreateCommand command)
        => await Create<OrderCreateCommand, int>(command);

    [HttpPut("Update")]
    public async Task<IActionResult> UpdateOrder([FromBody] OrderUpdateCommand command)
        => await Edit(command);

    [HttpDelete("Delete")]
    public async Task<IActionResult> DeleteOrder([FromBody] OrderDeleteCommand command)
        => await Delete(command);
    #endregion

    #region Queries
    [HttpGet("GetById")]
    public async Task<IActionResult> GetOrderById([FromQuery] OrderGetByIdQuery query)
        => await Query<OrderGetByIdQuery, OrderQr?>(query);

    [HttpGet("GetSelectList")]
    public async Task<IActionResult> GetOrderSelectList([FromQuery] OrderGetSelectListQuery query)
        => await Query<OrderGetSelectListQuery, List<OrderSelectItemQr>>(query);

    [HttpGet("GetPagedFilter")]
    public async Task<IActionResult> GetOrderPagedFilter([FromQuery] OrderGetPagedFilterQuery query)
        => await Query<OrderGetPagedFilterQuery, PagedData<OrderListItemQr>>(query);
    #endregion
}
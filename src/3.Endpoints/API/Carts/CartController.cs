using testi.Core.RequestResponse.Carts.Commands.Create;
using testi.Core.RequestResponse.Carts.Commands.Delete;
using testi.Core.RequestResponse.Carts.Commands.Update;
using testi.Core.RequestResponse.Carts.Queries.GetById;
using testi.Core.RequestResponse.Carts.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Carts.Queries.GetSelectList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zamin.Core.RequestResponse.Queries;
using Zamin.EndPoints.Web.Controllers;

namespace testi.Endpoints.API.Carts;

[Route("api/[controller]")]
[Authorize]
public sealed class CartController : BaseController
{
    #region Commands
    [HttpPost("Create")]
    public async Task<IActionResult> CreateCart([FromBody] CartCreateCommand command)
        => await Create<CartCreateCommand, int>(command);

    [HttpPut("Update")]
    public async Task<IActionResult> UpdateCart([FromBody] CartUpdateCommand command)
        => await Edit(command);

    [HttpDelete("Delete")]
    public async Task<IActionResult> DeleteCart([FromBody] CartDeleteCommand command)
        => await Delete(command);
    [HttpDelete("DeleteCartItem")]
    public async Task<IActionResult> DeleteCartItem([FromBody] CartItemDeleteCommand command)
   => await Delete(command);
    [HttpPost("CreatePaymentGateway")]
    public async Task<IActionResult> CreatePaymentGateway([FromBody] PaymentGatewayCreateCommand command)
        => await Create<PaymentGatewayCreateCommand, string>(command);
    [HttpPost("CreateCartItem")]
    public async Task<IActionResult> CreateCartItem([FromBody] CartItemCreateCommand command)
    => await Create<CartItemCreateCommand, int>(command);
    #endregion

    #region Queries
    [HttpGet("GetById")]
    public async Task<IActionResult> GetCartById([FromQuery] CartGetByIdQuery query)
        => await Query<CartGetByIdQuery, CartQr?>(query);

    [HttpGet("GetSelectList")]
    public async Task<IActionResult> GetCartSelectList([FromQuery] CartGetSelectListQuery query)
        => await Query<CartGetSelectListQuery, List<CartSelectItemQr>>(query);

    [HttpGet("GetPagedFilter")]
    public async Task<IActionResult> GetCartPagedFilter([FromQuery] CartGetPagedFilterQuery query)
        => await Query<CartGetPagedFilterQuery, PagedData<CartListItemQr>>(query);
    #endregion
}
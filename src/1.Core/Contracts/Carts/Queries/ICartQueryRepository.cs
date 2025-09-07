using Zamin.Core.RequestResponse.Queries;
using testi.Core.RequestResponse.Carts.Queries.GetById;
using testi.Core.RequestResponse.Carts.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Carts.Queries.GetSelectList;

namespace testi.Core.Contracts.Carts.Queries;

public interface ICartQueryRepository
{
    Task<CartQr?> ExecuteAsync(CartGetByIdQuery query);

    Task<List<CartSelectItemQr>> ExecuteAsync(CartGetSelectListQuery query);

    Task<PagedData<CartListItemQr>> ExecuteAsync(CartGetPagedFilterQuery query);
}
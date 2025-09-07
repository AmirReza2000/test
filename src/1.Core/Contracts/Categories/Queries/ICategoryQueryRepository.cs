using Zamin.Core.RequestResponse.Queries;
using testi.Core.RequestResponse.Categories.Queries.GetById;
using testi.Core.RequestResponse.Categories.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Categories.Queries.GetSelectList;

namespace testi.Core.Contracts.Categories.Queries;

public interface ICategoryQueryRepository
{
    Task<CategoryQr?> ExecuteAsync(CategoryGetByIdQuery query);

    Task<List<CategorySelectItemQr>> ExecuteAsync(CategoryGetSelectListQuery query);

    Task<PagedData<CategoryListItemQr>> ExecuteAsync(CategoryGetPagedFilterQuery query);
}
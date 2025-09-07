using Zamin.Core.RequestResponse.Queries;

namespace testi.Core.RequestResponse.Categories.Queries.GetPagedFilter;

public sealed class CategoryGetPagedFilterQuery : PageQuery<PagedData<CategoryListItemQr>>
{
    public bool? InActive { get; set; }
}
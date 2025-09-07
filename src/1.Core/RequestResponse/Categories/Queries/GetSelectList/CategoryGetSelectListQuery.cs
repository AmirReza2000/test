using Zamin.Core.RequestResponse.Queries;

namespace testi.Core.RequestResponse.Categories.Queries.GetSelectList;

public sealed class CategoryGetSelectListQuery : IQuery<List<CategorySelectItemQr>>
{
    public bool? InActive { get; set; }

}
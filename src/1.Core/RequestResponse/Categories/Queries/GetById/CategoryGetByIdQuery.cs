using Zamin.Core.RequestResponse.Queries;

namespace testi.Core.RequestResponse.Categories.Queries.GetById;

public sealed class CategoryGetByIdQuery : IQuery<CategoryQr?>
{
    public int Id { get; set; }
}
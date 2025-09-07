using Zamin.Core.RequestResponse.Queries;

namespace testi.Core.RequestResponse.Articles.Queries.GetById;

public sealed class ArticleGetByIdQuery : IQuery<ArticleQr?>
{
    public int Id { get; set; }
}
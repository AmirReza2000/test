using testi.Core.Domain.Articles.Parameters;
using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Articles.Commands.Create;

public sealed class ArticleCreateCommand : ICommand<int>
{
    public string Author { get; set; }
    public string Name { get; set; }
    public string Body { get; set; }
    public string? Image { get; set; }

    public ArticleCreateParameter ToParameter() => new(Author, Name, Body, Image);
}
using Zamin.Core.RequestResponse.Commands;
using testi.Core.Domain.Articles.Parameters;

namespace testi.Core.RequestResponse.Articles.Commands.Update;

public sealed class ArticleUpdateCommand : ICommand
{
    public int Id { get; set; }
    public string Author { get; set; }
    public string Name { get; set; }
    public string Body { get; set; }
    public string? Image { get; set; }

    public ArticleUpdateParameter ToParameter() => new(Author, Name, Body, Image);
}
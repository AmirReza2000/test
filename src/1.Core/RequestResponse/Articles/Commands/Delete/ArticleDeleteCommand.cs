using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Articles.Commands.Delete;

public sealed class ArticleDeleteCommand : ICommand
{
    public int Id { get; set; }
}
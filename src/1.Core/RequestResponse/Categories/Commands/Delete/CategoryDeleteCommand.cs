using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Categories.Commands.Delete;

public sealed class CategoryDeleteCommand : ICommand
{
    public int Id { get; set; }
}
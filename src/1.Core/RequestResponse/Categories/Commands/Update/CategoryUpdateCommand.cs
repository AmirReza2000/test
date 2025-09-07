using testi.Core.Domain.Categories.Parameters;
using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Categories.Commands.Update;

public sealed class CategoryUpdateCommand : ICommand
{
    public int Id { get; set; }
    public string Name { get; set; }
    public bool InActive { get; set; }
    public string CoverImage { get; set; }

    public CategoryUpdateParameter ToParameter() => new(Name, InActive, CoverImage);
}
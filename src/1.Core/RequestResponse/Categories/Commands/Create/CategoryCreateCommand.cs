using testi.Core.Domain.Categories.Parameters;
using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Categories.Commands.Create;

public sealed class CategoryCreateCommand : ICommand<int>
{
    public string Name { get; set; }
    public bool InActive { get; set; }
    public string CoverImage { get; set; }

    public CategoryCreateParameter ToParameter() => new(Name, InActive, CoverImage);
}
using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Utilities;
using testi.Core.Contracts.Categories.Commands;
using testi.Core.Domain.Categories.Entities;
using testi.Core.RequestResponse.Categories.Commands.Create;

namespace testi.Core.ApplicationService.Categories.Commands.Create;

public class CategoryCreateHandler : CommandHandler<CategoryCreateCommand, int>
{
    private readonly ICategoryCommandRepository _commandRepository;

    public CategoryCreateHandler(ZaminServices zaminServices, ICategoryCommandRepository commandRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
    }

    public override async Task<CommandResult<int>> Handle(CategoryCreateCommand command)
    {
        Category entity = new(command.ToParameter());

        await _commandRepository.InsertAsync(entity);

        await _commandRepository.CommitAsync();

        return await OkAsync(entity.Id);
    }
}
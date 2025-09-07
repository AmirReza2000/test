using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.Domain.Exceptions;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Utilities;
using testi.Core.Contracts.Categories.Commands;
using testi.Core.Domain.Categories.Entities;
using testi.Core.RequestResponse.Categories.Commands.Delete;

namespace testi.Core.ApplicationService.Categories.Commands.Delete;

public class CategoryDeleteHandler : CommandHandler<CategoryDeleteCommand>
{
    private readonly ICategoryCommandRepository _commandRepository;

    public CategoryDeleteHandler(ZaminServices zaminServices, ICategoryCommandRepository commandRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
    }

    public override async Task<CommandResult> Handle(CategoryDeleteCommand command)
    {
        Category entity = await _commandRepository.GetAsync(command.Id);

        if (entity is null)
        {
            throw new InvalidEntityStateException("VALIDATION_ERROR_NOT_EXIST", nameof(entity));
        }

        entity.Delete();

        _commandRepository.Delete(entity);

        await _commandRepository.CommitAsync();

        return Ok();
    }
}
using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.Domain.Exceptions;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Utilities;
using testi.Core.Contracts.Users.Commands;
using testi.Core.Domain.Users.Entities;
using testi.Core.RequestResponse.Users.Commands.Delete;

namespace testi.Core.ApplicationService.Users.Commands.Delete;

public class UserDeleteHandler : CommandHandler<UserDeleteCommand>
{
    private readonly IUserCommandRepository _commandRepository;

    public UserDeleteHandler(ZaminServices zaminServices, IUserCommandRepository commandRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
    }

    public override async Task<CommandResult> Handle(UserDeleteCommand command)
    {
        User entity = await _commandRepository.GetAsync(command.Id);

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
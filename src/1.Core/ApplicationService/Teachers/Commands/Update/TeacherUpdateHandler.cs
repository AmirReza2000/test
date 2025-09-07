using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.Domain.Exceptions;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Utilities;
using testi.Core.Contracts.Teachers.Commands;
using testi.Core.Domain.Teachers.Entities;
using testi.Core.RequestResponse.Teachers.Commands.Update;

namespace testi.Core.ApplicationService.Teachers.Commands.Update;

public class TeacherUpdateHandler : CommandHandler<TeacherUpdateCommand>
{
    private readonly ITeacherCommandRepository _commandRepository;

    public TeacherUpdateHandler(ZaminServices zaminServices, ITeacherCommandRepository commandRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
    }

    public override async Task<CommandResult> Handle(TeacherUpdateCommand command)
    {
        Teacher entity = await _commandRepository.GetAsync(command.Id);

        if (entity is null)
        {
            throw new InvalidEntityStateException("VALIDATION_ERROR_NOT_EXIST", nameof(entity));
        }

        entity.Update(command.ToParameter());

        await _commandRepository.CommitAsync();

        return Ok();
    }
}
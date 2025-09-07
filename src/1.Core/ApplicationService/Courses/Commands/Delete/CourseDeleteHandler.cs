using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.Domain.Exceptions;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Utilities;
using testi.Core.Contracts.Courses.Commands;
using testi.Core.Domain.Courses.Entities;
using testi.Core.RequestResponse.Courses.Commands.Delete;

namespace testi.Core.ApplicationService.Courses.Commands.Delete;

public class CourseDeleteHandler : CommandHandler<CourseDeleteCommand>
{
    private readonly ICourseCommandRepository _commandRepository;

    public CourseDeleteHandler(ZaminServices zaminServices, ICourseCommandRepository commandRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
    }

    public override async Task<CommandResult> Handle(CourseDeleteCommand command)
    {
        Course entity = await _commandRepository.GetAsync(command.Id);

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
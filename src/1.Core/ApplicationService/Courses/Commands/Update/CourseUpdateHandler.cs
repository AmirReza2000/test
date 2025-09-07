using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.Domain.Exceptions;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Utilities;
using testi.Core.Contracts.Courses.Commands;
using testi.Core.Domain.Courses.Entities;
using testi.Core.RequestResponse.Courses.Commands.Update;

namespace testi.Core.ApplicationService.Courses.Commands.Update;

public class CourseUpdateHandler : CommandHandler<CourseUpdateCommand>
{
    private readonly ICourseCommandRepository _commandRepository;

    public CourseUpdateHandler(ZaminServices zaminServices, ICourseCommandRepository commandRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
    }

    public override async Task<CommandResult> Handle(CourseUpdateCommand command)
    {
        Course entity = await _commandRepository.GetAsync(command.Id);

        if (entity is null)
        {
            throw new InvalidEntityStateException("VALIDATION_ERROR_NOT_EXIST", nameof(entity));
        }

        entity.Update(command.ToParameter());

        await _commandRepository.CommitAsync();

        return Ok();
    }
}
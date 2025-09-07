using testi.Core.Contracts.Courses.Queries;
using testi.Core.Contracts.Teachers.Commands;
using testi.Core.Domain.Teachers.Entities;
using testi.Core.RequestResponse.Teachers.Commands.Delete;
using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.Domain.Exceptions;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Utilities;

namespace testi.Core.ApplicationService.Teachers.Commands.Delete;

public class TeacherDeleteHandler : CommandHandler<TeacherDeleteCommand>
{
    private readonly ITeacherCommandRepository _commandRepository;
    private readonly ICourseQueryRepository _courseQueryRepository;

    public TeacherDeleteHandler(ZaminServices zaminServices, ITeacherCommandRepository commandRepository, ICourseQueryRepository courseQueryRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
        _courseQueryRepository = courseQueryRepository;
    }

    public override async Task<CommandResult> Handle(TeacherDeleteCommand command)
    {
        Teacher entity = await _commandRepository.GetGraphAsync(command.Id);

        if (entity is null)
        {
            throw new InvalidEntityStateException("VALIDATION_ERROR_NOT_EXIST", nameof(entity));
        }
        //if (entity.Courses.Any())
        //{
        //    result.AddMessage(_zaminServices.Translator[ProjectValidationError.VALIDATION_ERROR_NOT_POSSIBLE_TO_DELETE_USED_ITEM]);
        //    return await ResultAsync(ApplicationServiceStatus.InvalidDomainState);
        //}

        entity.Delete();
        _commandRepository.Delete(entity);

        await _commandRepository.CommitAsync();

        return Ok();
    }
}
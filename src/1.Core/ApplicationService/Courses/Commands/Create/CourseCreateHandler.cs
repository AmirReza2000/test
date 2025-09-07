using testi.Core.Contracts.Courses.Commands;
using testi.Core.Contracts.Teachers.Commands;
using testi.Core.Domain.Courses.Entities;
using testi.Core.RequestResponse.Courses.Commands.Create;
using testi.Core.Resources;
using testi.Core.Resources.Messages;
using testi.Core.Resources.Utility;
using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Core.RequestResponse.Common;
using Zamin.Utilities;

namespace testi.Core.ApplicationService.Courses.Commands.Create;

public class CourseCreateHandler : CommandHandler<CourseCreateCommand, int>
{
    private readonly ICourseCommandRepository _commandRepository;
    private readonly ITeacherCommandRepository _teacherCommandRepository;

    public CourseCreateHandler(ZaminServices zaminServices, ICourseCommandRepository commandRepository, ITeacherCommandRepository teacherCommandRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
        _teacherCommandRepository = teacherCommandRepository;
    }

    public override async Task<CommandResult<int>> Handle(CourseCreateCommand command)
    {

        var isExists = _commandRepository.Exists(c => c.Title == command.Title.Fix());

        if (isExists)
        {
            var errorMessage = string.Format
                (format: Errors.AlreadyExists,
                arg0: DataDictionary.Course);

            result.AddMessage(errorMessage);

            return await ResultAsync(0, ApplicationServiceStatus.InvalidDomainState);
        }

        var teacher = await _teacherCommandRepository.GetAsync(command.TecherId);

        if (teacher == null)
        {
            result.AddMessage("techer not found");
            return await ResultAsync(0, ApplicationServiceStatus.NotFound);
        }


        Course entity = new(command.ToParameter());

        entity.Teacher = teacher;

        await _commandRepository.InsertAsync(entity);

        await _commandRepository.CommitAsync();

        return await OkAsync(entity.Id);
    }
}
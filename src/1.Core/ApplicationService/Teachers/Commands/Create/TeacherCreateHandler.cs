using testi.Core.Contracts.Teachers.Commands;
using testi.Core.Domain.Teachers.Entities;
using testi.Core.RequestResponse.Teachers.Commands.Create;
using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Utilities;

namespace testi.Core.ApplicationService.Teachers.Commands.Create;

public class TeacherCreateHandler : CommandHandler<TeacherCreateCommand, int>
{
    private readonly ITeacherCommandRepository _commandRepository;

    public TeacherCreateHandler(ZaminServices zaminServices, ITeacherCommandRepository commandRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
    }

    public override async Task<CommandResult<int>> Handle(TeacherCreateCommand command)
    {
        Teacher entity = new(command.ToParameter());

        await _commandRepository.InsertAsync(entity);

        await _commandRepository.CommitAsync();

        return await OkAsync(entity.Id);
    }
}
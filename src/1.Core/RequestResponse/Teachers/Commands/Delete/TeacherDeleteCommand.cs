using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Teachers.Commands.Delete;

public sealed class TeacherDeleteCommand : ICommand
{
    public int Id { get; set; }
}
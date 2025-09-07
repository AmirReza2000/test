using testi.Core.Domain.Teachers.Parameters;
using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Teachers.Commands.Create;

public sealed class TeacherCreateCommand : ICommand<int>
{
    public string FullName { get; set; }
    public string Skill { get; set; }
    public string Descirption { get; set; }
    public string? CoverImage { get; set; }
    public TeacherCreateParameter ToParameter() => new(FullName, Skill, Descirption, CoverImage);
}
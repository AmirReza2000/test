using testi.Core.Domain.Teachers.Parameters;
using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Teachers.Commands.Update;

public sealed class TeacherUpdateCommand : ICommand
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Skill { get; set; }
    public string Descirption { get; set; }
    public string? CoverImage { get; set; }

    public TeacherUpdateParameter ToParameter() => new(FullName, Skill, Descirption, CoverImage);
}
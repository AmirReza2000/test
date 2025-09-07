using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Courses.Commands.Delete;

public sealed class CourseDeleteCommand : ICommand
{
    public int Id { get; set; }
}
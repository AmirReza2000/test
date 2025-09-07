using Zamin.Core.RequestResponse.Queries;

namespace testi.Core.RequestResponse.Courses.Queries.GetById;

public sealed class CourseGetByIdQuery : IQuery<CourseQr?>
{
    public int Id { get; set; }
}
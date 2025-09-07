using Zamin.Core.RequestResponse.Queries;

namespace testi.Core.RequestResponse.Teachers.Queries.GetById;

public sealed class TeacherGetByIdQuery : IQuery<TeacherQr?>
{
    public int Id { get; set; }
}
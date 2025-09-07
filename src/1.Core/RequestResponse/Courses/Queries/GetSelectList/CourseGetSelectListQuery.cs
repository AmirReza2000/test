using Zamin.Core.RequestResponse.Queries;

namespace testi.Core.RequestResponse.Courses.Queries.GetSelectList;

public sealed class CourseGetSelectListQuery : IQuery<List<CourseSelectItemQr>>
{
    public bool? InActive { get; set; }
    public int? CategoryId { get; set; }

}
using Zamin.Core.RequestResponse.Queries;

namespace testi.Core.RequestResponse.Courses.Queries.GetPagedFilter;

public sealed class CourseGetPagedFilterQuery : PageQuery<PagedData<CourseListItemQr>>
{
    public bool? InActive { get; set; }
    public int? CategoryId { get; set; }

}
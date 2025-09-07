using testi.Core.RequestResponse.Courses.Queries.GetById;
using testi.Core.RequestResponse.Courses.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Courses.Queries.GetSelectList;
using Zamin.Core.RequestResponse.Queries;

namespace testi.Core.Contracts.Courses.Queries;

public interface ICourseQueryRepository
{
    Task<bool> IsExist(int id);
    Task<CourseQr?> ExecuteAsync(CourseGetByIdQuery query);

    Task<List<CourseSelectItemQr>> ExecuteAsync(CourseGetSelectListQuery query);

    Task<PagedData<CourseListItemQr>> ExecuteAsync(CourseGetPagedFilterQuery query);
}
using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;
using testi.Core.Contracts.Courses.Queries;
using testi.Core.RequestResponse.Courses.Queries.GetPagedFilter;

namespace testi.Core.ApplicationService.Courses.Queries.GetPagedFilter;

public sealed class CourseGetPagedFilterHandler : QueryHandler<CourseGetPagedFilterQuery, PagedData<CourseListItemQr>>
{
    private readonly ICourseQueryRepository _queryRepository;

    public CourseGetPagedFilterHandler(ZaminServices zaminServices, ICourseQueryRepository queryRepository) 
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<PagedData<CourseListItemQr>>> Handle(CourseGetPagedFilterQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}
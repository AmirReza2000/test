using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;
using testi.Core.Contracts.Courses.Queries;
using testi.Core.RequestResponse.Courses.Queries.GetSelectList;

namespace testi.Core.ApplicationService.Courses.Queries.GetSelectList;

public sealed class CourseGetSelectListHandler : QueryHandler<CourseGetSelectListQuery, List<CourseSelectItemQr>>
{
    private readonly ICourseQueryRepository _queryRepository;

    public CourseGetSelectListHandler(ZaminServices zaminServices, ICourseQueryRepository queryRepository) 
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<List<CourseSelectItemQr>>> Handle(CourseGetSelectListQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}
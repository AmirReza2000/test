using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;
using testi.Core.Contracts.Courses.Queries;
using testi.Core.RequestResponse.Courses.Queries.GetById;

namespace testi.Core.ApplicationService.Courses.Queries.GetById;

public sealed class CourseGetByIdHandler : QueryHandler<CourseGetByIdQuery, CourseQr?>
{
    private readonly ICourseQueryRepository _queryRepository;

    public CourseGetByIdHandler(ZaminServices zaminServices, ICourseQueryRepository queryRepository) 
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<CourseQr?>> Handle(CourseGetByIdQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}
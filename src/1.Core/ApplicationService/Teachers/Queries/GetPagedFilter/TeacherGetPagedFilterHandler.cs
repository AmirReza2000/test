using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;
using testi.Core.Contracts.Teachers.Queries;
using testi.Core.RequestResponse.Teachers.Queries.GetPagedFilter;

namespace testi.Core.ApplicationService.Teachers.Queries.GetPagedFilter;

public sealed class TeacherGetPagedFilterHandler : QueryHandler<TeacherGetPagedFilterQuery, PagedData<TeacherListItemQr>>
{
    private readonly ITeacherQueryRepository _queryRepository;

    public TeacherGetPagedFilterHandler(ZaminServices zaminServices, ITeacherQueryRepository queryRepository) 
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<PagedData<TeacherListItemQr>>> Handle(TeacherGetPagedFilterQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}
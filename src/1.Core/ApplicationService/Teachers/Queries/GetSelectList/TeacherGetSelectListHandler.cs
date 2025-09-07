using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;
using testi.Core.Contracts.Teachers.Queries;
using testi.Core.RequestResponse.Teachers.Queries.GetSelectList;

namespace testi.Core.ApplicationService.Teachers.Queries.GetSelectList;

public sealed class TeacherGetSelectListHandler : QueryHandler<TeacherGetSelectListQuery, List<TeacherSelectItemQr>>
{
    private readonly ITeacherQueryRepository _queryRepository;

    public TeacherGetSelectListHandler(ZaminServices zaminServices, ITeacherQueryRepository queryRepository) 
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<List<TeacherSelectItemQr>>> Handle(TeacherGetSelectListQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}
using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;
using testi.Core.Contracts.Teachers.Queries;
using testi.Core.RequestResponse.Teachers.Queries.GetById;

namespace testi.Core.ApplicationService.Teachers.Queries.GetById;

public sealed class TeacherGetByIdHandler : QueryHandler<TeacherGetByIdQuery, TeacherQr?>
{
    private readonly ITeacherQueryRepository _queryRepository;

    public TeacherGetByIdHandler(ZaminServices zaminServices, ITeacherQueryRepository queryRepository) 
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<TeacherQr?>> Handle(TeacherGetByIdQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}
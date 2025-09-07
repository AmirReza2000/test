using testi.Core.Contracts.Users.Queries;
using testi.Core.RequestResponse.Users.Queries.GerDashboardData;
using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;

namespace testi.Core.ApplicationService.Users.Queries.GetById;

public sealed class GetDashboardDataHandler : QueryHandler<GetDashboardDataQuery, DashboardDataQr>
{
    private readonly IUserQueryRepository _queryRepository;

    public GetDashboardDataHandler(ZaminServices zaminServices, IUserQueryRepository queryRepository)
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<DashboardDataQr?>> Handle(GetDashboardDataQuery query)
    {
        var result = await _queryRepository.ExecuteAsync(query);

        return Result(result);
    }
}
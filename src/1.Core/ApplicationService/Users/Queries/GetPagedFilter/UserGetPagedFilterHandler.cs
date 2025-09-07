using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;
using testi.Core.Contracts.Users.Queries;
using testi.Core.RequestResponse.Users.Queries.GetPagedFilter;

namespace testi.Core.ApplicationService.Users.Queries.GetPagedFilter;

public sealed class UserGetPagedFilterHandler : QueryHandler<UserGetPagedFilterQuery, PagedData<UserListItemQr>>
{
    private readonly IUserQueryRepository _queryRepository;

    public UserGetPagedFilterHandler(ZaminServices zaminServices, IUserQueryRepository queryRepository) 
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<PagedData<UserListItemQr>>> Handle(UserGetPagedFilterQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}
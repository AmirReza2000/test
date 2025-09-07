using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;
using testi.Core.Contracts.Users.Queries;
using testi.Core.RequestResponse.Users.Queries.GetSelectList;

namespace testi.Core.ApplicationService.Users.Queries.GetSelectList;

public sealed class UserGetSelectListHandler : QueryHandler<UserGetSelectListQuery, List<UserSelectItemQr>>
{
    private readonly IUserQueryRepository _queryRepository;

    public UserGetSelectListHandler(ZaminServices zaminServices, IUserQueryRepository queryRepository) 
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<List<UserSelectItemQr>>> Handle(UserGetSelectListQuery query)
    {
        return Result(await _queryRepository.ExecuteAsync(query));
    }
}
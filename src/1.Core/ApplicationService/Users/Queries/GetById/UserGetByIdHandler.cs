using testi.Core.Contracts.Users.Queries;
using testi.Core.RequestResponse.Users.Queries.GetById;
using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;

namespace testi.Core.ApplicationService.Users.Queries.GetById;

public sealed class UserGetByIdHandler : QueryHandler<UserGetByIdQuery, UserQr?>
{
    private readonly IUserQueryRepository _queryRepository;

    public UserGetByIdHandler(ZaminServices zaminServices, IUserQueryRepository queryRepository)
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<UserQr?>> Handle(UserGetByIdQuery query)
    {
        var result = await _queryRepository.ExecuteAsync(query);

        return Result(result);
    }
}
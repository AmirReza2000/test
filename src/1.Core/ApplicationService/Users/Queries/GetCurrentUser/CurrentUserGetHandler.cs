using testi.Core.Contracts.Users.Queries;
using testi.Core.RequestResponse.Users.Queries.GetCurrentUser;
using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.Domain.Exceptions;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;

namespace testi.Core.ApplicationService.Users.Queries.GetCurrentUser;

public sealed class CurrentUserGetHandler : QueryHandler<CurrentUserGetQuery, CurrentUserQr?>
{
    private readonly IUserQueryRepository _queryRepository;

    public CurrentUserGetHandler(ZaminServices zaminServices, IUserQueryRepository queryRepository)
        : base(zaminServices)
    {
        _queryRepository = queryRepository;
    }

    public override async Task<QueryResult<CurrentUserQr?>> Handle(CurrentUserGetQuery currentUserGetQuery)
    {
        var userId = _zaminServices.UserInfoService.UserIdOrDefault();

        if (!int.TryParse(userId, out int userIdInt) || userIdInt < 0)
        {
            throw new InvalidEntityStateException("ERROR_NOT_EXIST_{0}", "User");
        }

        var result = await _queryRepository.ExecuteAsync(userIdInt);

        return Result(result);
    }
}
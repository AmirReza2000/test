using testi.Core.RequestResponse.Users.Queries.GerDashboardData;
using testi.Core.RequestResponse.Users.Queries.GetById;
using testi.Core.RequestResponse.Users.Queries.GetCurrentUser;
using testi.Core.RequestResponse.Users.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Users.Queries.GetSelectList;
using Zamin.Core.RequestResponse.Queries;

namespace testi.Core.Contracts.Users.Queries;

public interface IUserQueryRepository
{
    Task<UserQr?> ExecuteAsync(UserGetByIdQuery query);

    Task<List<UserSelectItemQr>> ExecuteAsync(UserGetSelectListQuery query);

    Task<PagedData<UserListItemQr>> ExecuteAsync(UserGetPagedFilterQuery query);

    Task<CurrentUserQr?> ExecuteAsync(int id);
    Task<DashboardDataQr> ExecuteAsync(GetDashboardDataQuery query);
    Task<bool> IsUserExistAsync(string phoneNumber);
}
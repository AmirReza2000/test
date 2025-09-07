using testi.Core.Contracts.Users.Queries;
using testi.Core.RequestResponse.Users.Queries.GerDashboardData;
using testi.Core.RequestResponse.Users.Queries.GetById;
using testi.Core.RequestResponse.Users.Queries.GetCurrentUser;
using testi.Core.RequestResponse.Users.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Users.Queries.GetSelectList;
using testi.Infra.Data.Sql.Queries.Common;
using testi.Infra.Data.Sql.Queries.Courses.Entities;
using testi.Infra.Data.Sql.Queries.Users.Entities;
using Microsoft.EntityFrameworkCore;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Infra.Data.Sql.Queries;

namespace testi.Infra.Data.Sql.Queries.Users;

public class UserQueryRepository : BaseQueryRepository<QueryDbContext>, IUserQueryRepository
{
    public UserQueryRepository(QueryDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<UserQr?> ExecuteAsync(UserGetByIdQuery queryParams)
    {
        var query =
            await _dbContext.Users
            .Where(w => w.Id == queryParams.Id)
            .Select(a => (UserQr)a)
            .FirstOrDefaultAsync();

        return query;
    }
    public async Task<CurrentUserQr?> ExecuteAsync(int id)
    {
        var query =
            await _dbContext.Users
            .Where(w => w.Id == id)
            .Select(a => (CurrentUserQr)a)
            .FirstOrDefaultAsync();

        return query;
    }

    public async Task<List<UserSelectItemQr>> ExecuteAsync(UserGetSelectListQuery query)
    {
        return await _dbContext.Set<User>().Select(User => (UserSelectItemQr)User).ToListAsync();
    }

    public async Task<PagedData<UserListItemQr>> ExecuteAsync(UserGetPagedFilterQuery query)
    {
        var filter = _dbContext.Set<User>().AsQueryable();

        return await filter.ToPagedData(query, User => (UserListItemQr)User);
    }

    public async Task<bool> IsUserExistAsync(string phoneNumber)
    {
        var user = await _dbContext.Users
        .Select(s => new { s.EmailAddress, s.PhoneNumber })
        .Where(a => a.PhoneNumber == phoneNumber)
        .FirstOrDefaultAsync();

        return user == null ? false : true;
    }

    public async Task<DashboardDataQr> ExecuteAsync(GetDashboardDataQuery query)
    {
        var totalUsers = await _dbContext.Users.CountAsync();

        var totalRegisterToday = await _dbContext.Users
            .CountAsync(u => u.CreatedDateTime.HasValue && u.CreatedDateTime.Value.Date == DateTime.Now.Date);

        var totalCoursesSoldToday = await _dbContext.OrderItems.Include(a => a.Order)
            .Where(a => a.Order.IsOrderPaid == true && a.Order.CreatedDateTime.HasValue && a.Order.CreatedDateTime.Value.Date == DateTime.Now.Date)
            .CountAsync();
        var totalCoursesSold = await _dbContext.OrderItems.Include(a => a.Order)
             .Where(a => a.Order.IsOrderPaid == true)
             .CountAsync();

        var totalCourses = await _dbContext.Set<Course>().CountAsync();

        return new DashboardDataQr
        {
            TotalUsers = totalUsers,
            TotalRegisterToday = totalRegisterToday,
            TotalCoursesSoldToday = totalCoursesSoldToday,
            TotalCoursesSold = totalCoursesSold,
            TotalCourses = totalCourses
        };
    }
}
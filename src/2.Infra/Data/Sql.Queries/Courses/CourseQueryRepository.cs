using testi.Core.Contracts.Courses.Queries;
using testi.Core.RequestResponse.Courses.Queries.GetById;
using testi.Core.RequestResponse.Courses.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Courses.Queries.GetSelectList;
using testi.Infra.Data.Sql.Queries.Common;
using testi.Infra.Data.Sql.Queries.Courses.Entities;
using Microsoft.EntityFrameworkCore;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Infra.Data.Sql.Queries;
using Zamin.Utilities.Extensions;

namespace testi.Infra.Data.Sql.Queries.Courses;

public class CourseQueryRepository : BaseQueryRepository<QueryDbContext>, ICourseQueryRepository
{
    public CourseQueryRepository(QueryDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<CourseQr?> ExecuteAsync(CourseGetByIdQuery query)
    {
        return await _dbContext.Set<Course>()
            .Where(Course => Course.Id == query.Id)
            .Include(a => a.Teacher)
            .Include(a => a.Category)
            .Select(Course => (CourseQr)Course)
            .FirstOrDefaultAsync();
    }

    public async Task<List<CourseSelectItemQr>> ExecuteAsync(CourseGetSelectListQuery query)
    {
        return await _dbContext.Set<Course>()
            .WhereIf(query.CategoryId == default ? false : true, a => a.CategoryId == query.CategoryId)
            .WhereIf(query.InActive != null ? true : false, a => a.InActive == query.InActive)
            .Select(Course => (CourseSelectItemQr)Course).ToListAsync();
    }

    public async Task<PagedData<CourseListItemQr>> ExecuteAsync(CourseGetPagedFilterQuery query)
    {
        var filter = _dbContext.Set<Course>().AsQueryable()
            .WhereIf(query.CategoryId == default ? false : true, a => a.CategoryId == query.CategoryId)
            .WhereIf(query.InActive != null ? true : false, a => a.InActive == query.InActive)
;

        return await filter.ToPagedData(query, Course => (CourseListItemQr)Course);
    }

    public async Task<bool> IsExist(int id)
    {
        var res = await _dbContext.Set<Course>().AnyAsync(a => a.Id == id);
        return res;
    }

}
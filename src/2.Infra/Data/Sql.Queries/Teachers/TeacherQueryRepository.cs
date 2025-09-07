using testi.Core.Contracts.Teachers.Queries;
using testi.Core.RequestResponse.Teachers.Queries.GetById;
using testi.Core.RequestResponse.Teachers.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Teachers.Queries.GetSelectList;
using testi.Infra.Data.Sql.Queries.Common;
using testi.Infra.Data.Sql.Queries.Teachers.Entities;
using Microsoft.EntityFrameworkCore;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Infra.Data.Sql.Queries;

namespace testi.Infra.Data.Sql.Queries.Teachers;

public class TeacherQueryRepository : BaseQueryRepository<QueryDbContext>, ITeacherQueryRepository
{
    public TeacherQueryRepository(QueryDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<TeacherQr?> ExecuteAsync(TeacherGetByIdQuery query)
    {
        return await _dbContext.Set<Teacher>()
            .Where(Teacher => Teacher.Id == query.Id)
            .Select(Teacher => (TeacherQr)Teacher)
            .FirstOrDefaultAsync();
    }

    public async Task<List<TeacherSelectItemQr>> ExecuteAsync(TeacherGetSelectListQuery query)
    {
        return await _dbContext.Set<Teacher>().Select(Teacher => (TeacherSelectItemQr)Teacher).ToListAsync();
    }

    public async Task<PagedData<TeacherListItemQr>> ExecuteAsync(TeacherGetPagedFilterQuery query)
    {
        var filter = _dbContext.Set<Teacher>().AsQueryable();

        return await filter.ToPagedData(query, Teacher => (TeacherListItemQr)Teacher);
    }
}
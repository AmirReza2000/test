using testi.Core.Contracts.Categories.Queries;
using testi.Core.RequestResponse.Categories.Queries.GetById;
using testi.Core.RequestResponse.Categories.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Categories.Queries.GetSelectList;
using testi.Infra.Data.Sql.Queries.Categories.Entities;
using testi.Infra.Data.Sql.Queries.Common;
using Microsoft.EntityFrameworkCore;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Infra.Data.Sql.Queries;
using Zamin.Utilities.Extensions;

namespace testi.Infra.Data.Sql.Queries.Categories;

public class CategoryQueryRepository : BaseQueryRepository<QueryDbContext>, ICategoryQueryRepository
{
    public CategoryQueryRepository(QueryDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<CategoryQr?> ExecuteAsync(CategoryGetByIdQuery query)
    {
        return await _dbContext.Set<Category>()
            .Where(Category => Category.Id == query.Id)
            .Select(Category => (CategoryQr)Category)
            .FirstOrDefaultAsync();
    }

    public async Task<List<CategorySelectItemQr>> ExecuteAsync(CategoryGetSelectListQuery query)
    {
        return await _dbContext.Set<Category>()
                        .WhereIf(query.InActive == null ? false : true, a => a.InActive == query.InActive)
                        .Select(Category => (CategorySelectItemQr)Category)
                        .ToListAsync();
    }

    public async Task<PagedData<CategoryListItemQr>> ExecuteAsync(CategoryGetPagedFilterQuery query)
    {
        var filter = _dbContext.Set<Category>().AsQueryable()
                        .WhereIf(query.InActive != null ? true : false, a => a.InActive == query.InActive);

        return await filter.ToPagedData(query, Category => (CategoryListItemQr)Category);
    }
}
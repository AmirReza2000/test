using testi.Core.Contracts.Categories.Commands;
using testi.Core.Domain.Categories.Entities;
using testi.Infra.Data.Sql.Commands.Common;
using Zamin.Infra.Data.Sql.Commands;

namespace testi.Infra.Data.Sql.Commands.Categories;

public sealed class CategoryCommandRepository
    : BaseCommandRepository<Category, CommandDbContext, int>, ICategoryCommandRepository
{
    public CategoryCommandRepository(CommandDbContext dbContext) : base(dbContext)
    {
    }
}
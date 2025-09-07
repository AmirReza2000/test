using Zamin.Core.Contracts.Data.Commands;
using testi.Core.Domain.Categories.Entities;

namespace testi.Core.Contracts.Categories.Commands;

public interface ICategoryCommandRepository : ICommandRepository<Category, int>
{
}
using Zamin.Core.Contracts.Data.Commands;
using testi.Core.Domain.Teachers.Entities;

namespace testi.Core.Contracts.Teachers.Commands;

public interface ITeacherCommandRepository : ICommandRepository<Teacher, int>
{
}
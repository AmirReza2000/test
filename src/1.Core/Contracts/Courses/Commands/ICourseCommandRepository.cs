using Zamin.Core.Contracts.Data.Commands;
using testi.Core.Domain.Courses.Entities;

namespace testi.Core.Contracts.Courses.Commands;

public interface ICourseCommandRepository : ICommandRepository<Course, int>
{
}
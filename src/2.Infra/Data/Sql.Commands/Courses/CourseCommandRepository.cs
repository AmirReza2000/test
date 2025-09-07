using testi.Core.Contracts.Courses.Commands;
using testi.Core.Domain.Courses.Entities;
using testi.Infra.Data.Sql.Commands.Common;
using Zamin.Infra.Data.Sql.Commands;

namespace testi.Infra.Data.Sql.Commands.Courses;

public sealed class CourseCommandRepository
    : BaseCommandRepository<Course, CommandDbContext, int>, ICourseCommandRepository
{
    public CourseCommandRepository(CommandDbContext dbContext) : base(dbContext)
    {
    }
}
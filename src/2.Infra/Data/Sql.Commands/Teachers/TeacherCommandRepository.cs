using testi.Core.Contracts.Teachers.Commands;
using testi.Core.Domain.Teachers.Entities;
using testi.Infra.Data.Sql.Commands.Common;
using Zamin.Infra.Data.Sql.Commands;

namespace testi.Infra.Data.Sql.Commands.Teachers;

public sealed class TeacherCommandRepository
    : BaseCommandRepository<Teacher, CommandDbContext, int>, ITeacherCommandRepository
{
    public TeacherCommandRepository(CommandDbContext dbContext) : base(dbContext)
    {
    }
}
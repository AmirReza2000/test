using testi.Core.Contracts.SeedData;
using testi.Infra.Data.Sql.Commands.Common;
using testi.Infra.Data.Sql.Commands.Users.SeedBuilders;

namespace testi.Infra.Data.Sql.Commands.SeedData;

public class SeedDataHelper : ISeedDataHelper
{
    private readonly CommandDbContext _commandDbContext;

    public SeedDataHelper(CommandDbContext commandDbContext)
    {
        _commandDbContext = commandDbContext;
    }


    public void SeedData()
    {
        new DefaultUsersBuilder(_commandDbContext).Create();

    }

}

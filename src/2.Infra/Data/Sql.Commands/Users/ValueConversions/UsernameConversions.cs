using testi.Core.Domain.Users.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace testi.Infra.Data.Sql.Commands.Users.ValueConversions;

public class UsernameConversions : ValueConverter<Username, string>
{
    public UsernameConversions() : base(c => c.Value, c => Username.FromString(c))
    {
    }
}

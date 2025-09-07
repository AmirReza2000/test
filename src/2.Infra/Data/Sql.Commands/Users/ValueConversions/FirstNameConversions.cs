using testi.Core.Domain.Users.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace testi.Infra.Data.Sql.Commands.Users.ValueConversions;

public class FirstNameConversions : ValueConverter<FirstName, string>
{
    public FirstNameConversions() : base(c => c.Value, c => FirstName.FromString(c))
    {
    }
}

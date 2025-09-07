using testi.Core.Domain.Users.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace testi.Infra.Data.Sql.Commands.Users.ValueConversions;

public class LastNameConversions : ValueConverter<LastName, string>
{
    public LastNameConversions() : base(c => c.Value, c => LastName.FromString(c))
    {
    }
}

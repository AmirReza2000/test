using testi.Core.Domain.Users.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace testi.Infra.Data.Sql.Commands.Users.ValueConversions;

public class PasswordConversions : ValueConverter<Password, string>
{
    public PasswordConversions() : base(c => c.Value, c => Password.FromString(c))
    {
    }
}

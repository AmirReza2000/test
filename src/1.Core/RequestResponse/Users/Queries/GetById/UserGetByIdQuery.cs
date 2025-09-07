using Zamin.Core.RequestResponse.Queries;

namespace testi.Core.RequestResponse.Users.Queries.GetById;

public sealed class UserGetByIdQuery : IQuery<UserQr?>
{
    public int Id { get; set; }
}
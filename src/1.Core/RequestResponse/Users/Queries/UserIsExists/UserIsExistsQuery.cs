using Zamin.Core.RequestResponse.Queries;

namespace testi.Core.RequestResponse.Users.Queries.UserIsExists;

public sealed class UserIsExistsQuery : IQuery<bool>
{
    public string PhoneNumber { get; set; }
}
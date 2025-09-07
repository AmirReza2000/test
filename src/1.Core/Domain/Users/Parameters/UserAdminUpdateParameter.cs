namespace testi.Core.Domain.Users.Parameters;

public sealed record class UserAdminUpdateParameter(string PhoneNumber, string EmailAddress, string Role);

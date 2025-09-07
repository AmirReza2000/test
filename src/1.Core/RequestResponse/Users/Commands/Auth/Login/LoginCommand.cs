using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Users.Commands.Auth.Login;

public record LoginCommand(string PhoneNumber, string OTPCode, bool RememberMe) : ICommand<LoginResult>;

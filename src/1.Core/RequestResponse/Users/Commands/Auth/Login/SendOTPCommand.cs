using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Users.Commands.Auth.Login;

public record SendOTPCommand(string PhoneNumber) : ICommand;

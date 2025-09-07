using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Users.Commands.ChangePassword;

public record ChangePasswordCommand(string NewPassword, int UserId) : ICommand;


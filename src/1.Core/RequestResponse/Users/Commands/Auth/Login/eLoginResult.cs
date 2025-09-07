namespace testi.Core.RequestResponse.Users.Commands.Auth.Login;

public enum eLoginResult
{
    Success = 1,
    UserNotFound = 2,
    UserLock = 3,
    EnforceChangePassword = 4,
    CodeHasExpired = 5
}

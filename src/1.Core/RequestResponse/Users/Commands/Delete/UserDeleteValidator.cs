using FluentValidation;

namespace testi.Core.RequestResponse.Users.Commands.Delete;

public sealed class UserDeleteValidator : AbstractValidator<UserDeleteCommand>
{
    public UserDeleteValidator()
    {
    }
}
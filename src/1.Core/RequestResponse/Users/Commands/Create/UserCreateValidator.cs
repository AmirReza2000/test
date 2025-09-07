using testi.Core.RequestResponse.Users.FluentUserValidation;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Users.Commands.Create;

public sealed class UserCreateValidator : AbstractValidator<UserCreateCommand>
{
    public UserCreateValidator(ITranslator translator)
    {
        RuleFor(c => c.Password).ValidatePassword(translator);
        RuleFor(c => c.Username).ValidateUsername(translator);
        RuleFor(c => c.FirstName).ValidateFirstName(translator);
        RuleFor(c => c.LastName).ValidateLastName(translator);
    }
}
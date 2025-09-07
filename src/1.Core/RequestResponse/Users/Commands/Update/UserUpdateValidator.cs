using testi.Core.RequestResponse.Users.FluentUserValidation;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Users.Commands.Update;

public sealed class UserUpdateValidator : AbstractValidator<UserUpdateCommand>
{
    public UserUpdateValidator(ITranslator translator)
    {
        RuleFor(x => x.PhoneNumber).ValidatePhoneNumber(translator);
        RuleFor(x => x.EmailAddress).ValidateEmailAddress(translator);
    }
}
using testi.Core.RequestResponse.Users.Commands.Auth.Login;
using testi.Core.RequestResponse.Users.FluentUserValidation;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Users.Commands.Create;

public class RegisterValidator : AbstractValidator<RegisterCommand>
{
    public RegisterValidator(ITranslator translator)
    {
        RuleFor(c => c.EmailAddress).ValidateEmailAddress(translator);
        RuleFor(c => c.FirstName).ValidateFirstName(translator);
        RuleFor(c => c.LastName).ValidateLastName(translator);
        RuleFor(c => c.PhoneNumber).ValidatePhoneNumber(translator);
    }
}
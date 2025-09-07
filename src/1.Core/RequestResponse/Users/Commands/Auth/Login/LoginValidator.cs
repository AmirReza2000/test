using testi.Core.RequestResponse.Users.Commands.Auth.Login;
using testi.Core.RequestResponse.Users.FluentUserValidation;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Users.Commands.Create;

public sealed class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator(ITranslator translator)
    {
        RuleFor(c => c.PhoneNumber).ValidatePhoneNumber(translator);
        RuleFor(c => c.OTPCode).Cascade(CascadeMode.Stop).ValidateOTPCode(translator);
    }
}
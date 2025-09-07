using testi.Core.RequestResponse.Users.FluentUserValidation;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Users.Commands.Auth.Login;

public sealed class SendOTPValidator : AbstractValidator<SendOTPCommand>
{
    public SendOTPValidator(ITranslator translator)
    {
        RuleFor(c => c.PhoneNumber).ValidatePhoneNumber(translator);
    }
}
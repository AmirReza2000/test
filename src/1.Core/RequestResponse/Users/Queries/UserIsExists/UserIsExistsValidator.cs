using testi.Core.RequestResponse.Users.FluentUserValidation;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Users.Queries.UserIsExists;

public class UserIsExistsValidator : AbstractValidator<UserIsExistsQuery>
{
    public UserIsExistsValidator(ITranslator translator)
    {
        RuleFor(a => a.PhoneNumber).ValidatePhoneNumber(translator);
    }
}

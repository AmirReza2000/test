using testi.Core.RequestResponse.Users.Commands.UserUpdateByAdmin;
using testi.Core.RequestResponse.Users.FluentUserValidation;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Users.Commands.AdminUpdate
{
    public class UserUpdateByAdminValidator : AbstractValidator<UserUpdateByAdminCommand>
    {
        public UserUpdateByAdminValidator(ITranslator translator)
        {
            RuleFor(x => x.PhoneNumber).ValidatePhoneNumber(translator);
            RuleFor(x => x.EmailAddress).ValidateEmailAddress(translator);
            RuleFor(x => x.Role).ValidateRole(translator);
        }
    }
}

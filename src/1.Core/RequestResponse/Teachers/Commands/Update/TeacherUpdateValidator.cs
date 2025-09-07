using testi.Core.RequestResponse.Teachers.FluentValidation;
using testi.Core.Resources;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Teachers.Commands.Update;

public sealed class TeacherUpdateValidator : AbstractValidator<TeacherUpdateCommand>
{
    public TeacherUpdateValidator(ITranslator translator)
    {
        RuleFor(c => c.Id).GreaterThan(0).WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_NUMBER_GRATER_THAN, "Id", "0"]);
        RuleFor(c => c.FullName).ValidateFullName(translator);
        RuleFor(c => c.Skill).ValidateSkill(translator);
        RuleFor(c => c.Descirption).ValidateDescription(translator);
        RuleFor(c => c.CoverImage).ValidateCoverImage(translator);
    }
}
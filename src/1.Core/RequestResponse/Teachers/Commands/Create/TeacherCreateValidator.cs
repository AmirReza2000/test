using testi.Core.RequestResponse.Teachers.FluentValidation;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Teachers.Commands.Create;

public sealed class TeacherCreateValidator : AbstractValidator<TeacherCreateCommand>
{
    public TeacherCreateValidator(ITranslator translator)
    {
        RuleFor(c => c.FullName).ValidateFullName(translator);
        RuleFor(c => c.Skill).ValidateSkill(translator);
        RuleFor(c => c.Descirption).ValidateDescription(translator);
        RuleFor(c => c.CoverImage).ValidateCoverImage(translator);
    }
}
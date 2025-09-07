using testi.Core.Resources;
using testi.Core.Resources.Entity;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Teachers.FluentValidation
{
    public static class FluentTeacherValidation
    {
        public static IRuleBuilderOptions<T, string?> ValidateFullName<T>(this IRuleBuilder<T, string?> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .NotEmpty().WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_REQUIRED, ProjectTranslation.FullName])
                .Length(TeacherConsts.FullNameMinLength, TeacherConsts.FullNameMaxLength)
                .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_STRING_LENGTH_BETWEEN, TeacherConsts.FullNameMinLength.ToString(), TeacherConsts.FullNameMaxLength.ToString(), ProjectTranslation.FullName]);
        }

        public static IRuleBuilderOptions<T, string?> ValidateSkill<T>(this IRuleBuilder<T, string?> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .NotEmpty().WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_REQUIRED, ProjectTranslation.Skill])
                .Length(TeacherConsts.SkillMinLength, TeacherConsts.SkillMaxLength)
                .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_STRING_LENGTH_BETWEEN, TeacherConsts.SkillMinLength.ToString(), TeacherConsts.SkillMaxLength.ToString(), ProjectTranslation.Skill]);
        }

        public static IRuleBuilderOptions<T, string?> ValidateDescription<T>(this IRuleBuilder<T, string?> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .NotEmpty().WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_REQUIRED, ProjectTranslation.Description])
                .Length(TeacherConsts.DescriptionMinLength, TeacherConsts.DescriptionMaxLength)
                .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_STRING_LENGTH_BETWEEN, TeacherConsts.DescriptionMinLength.ToString(), TeacherConsts.DescriptionMaxLength.ToString(), ProjectTranslation.Description]);
        }

        public static IRuleBuilderOptions<T, string?> ValidateCoverImage<T>(this IRuleBuilder<T, string?> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .MaximumLength(TeacherConsts.CoverImageMaxLength)
                .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_STRING_LENGTH_BETWEEN, "0", TeacherConsts.CoverImageMaxLength.ToString(), "CoverImage"]);
        }
    }
}
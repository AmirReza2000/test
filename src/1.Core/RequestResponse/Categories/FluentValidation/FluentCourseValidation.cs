using testi.Core.Resources;
using testi.Core.Resources.Entity;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Categories.FluentValidation
{
    public static class FluentCourseValidation
    {
        public static IRuleBuilderOptions<T, string?> ValidateName<T>(this IRuleBuilder<T, string?> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .NotEmpty().WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_REQUIRED, arguments: ProjectTranslation.Name])
                .MaximumLength(CategoryConsts.NameMinLength)
                .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_STRING_MAX_LENGTH, CategoryConsts.NameMinLength.ToString(), ProjectTranslation.Title]);
        }

    }
}
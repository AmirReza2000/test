using testi.Core.Resources;
using testi.Core.Resources.Entity;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Carts.FluentValidation
{
    public static class FluentCartValidation
    {
        public static IRuleBuilderOptions<T, int> ValidateUserId<T>(this IRuleBuilder<T, int> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .GreaterThan(0).WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_NUMBER_GRATER_THAN, ProjectTranslation.UserId, "0"]);
        }

        public static IRuleBuilderOptions<T, int> ValidateCourseId<T>(this IRuleBuilder<T, int> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .GreaterThan(0).WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_NUMBER_GRATER_THAN, ProjectTranslation.CourseId, "0"]);
        }

        public static IRuleBuilderOptions<T, int> ValidateCartId<T>(this IRuleBuilder<T, int> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .GreaterThan(0).WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_NUMBER_GRATER_THAN, ProjectTranslation.CartId, "0"]);
        }

        public static IRuleBuilderOptions<T, Guid> ValidateBusinessId<T>(this IRuleBuilder<T, Guid> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .NotEmpty().WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_REQUIRED, ProjectTranslation.BusinessId]);
        }
    }
} 
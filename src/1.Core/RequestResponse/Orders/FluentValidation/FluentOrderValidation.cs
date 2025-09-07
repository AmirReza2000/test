using testi.Core.Resources;
using testi.Core.Resources.Entity;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Orders.FluentValidation
{
    public static class FluentOrderValidation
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

        public static IRuleBuilderOptions<T, int> ValidateOrderId<T>(this IRuleBuilder<T, int> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .GreaterThan(0).WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_NUMBER_GRATER_THAN, ProjectTranslation.OrderId, "0"]);
        }

        public static IRuleBuilderOptions<T, decimal> ValidatePriceAtPurchase<T>(this IRuleBuilder<T, decimal> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .GreaterThan(0).WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_NUMBER_GRATER_THAN, ProjectTranslation.PriceAtPurchase, "0"]);
        }

        public static IRuleBuilderOptions<T, string?> ValidateRefId<T>(this IRuleBuilder<T, string?> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .MaximumLength(OrderConsts.RefIdMaxLength)
                .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_STRING_LENGTH_BETWEEN, "0", OrderConsts.RefIdMaxLength.ToString()]);
        }

        public static IRuleBuilderOptions<T, Guid> ValidateBusinessId<T>(this IRuleBuilder<T, Guid> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .NotEmpty().WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_REQUIRED, ProjectTranslation.BusinessId]);
        }
    }
}
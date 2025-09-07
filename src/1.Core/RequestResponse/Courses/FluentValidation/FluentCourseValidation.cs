using testi.Core.Resources;
using testi.Core.Resources.Entity;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Courses.FluentValidation
{
    public static class FluentCourseValidation
    {
        public static IRuleBuilderOptions<T, string?> ValidateTitle<T>(this IRuleBuilder<T, string?> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .NotEmpty().WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_REQUIRED, arguments: ProjectTranslation.Title])
                .Length(CourseConsts.TitleMinLength, CourseConsts.TitleMaxLength)
                .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_STRING_LENGTH_BETWEEN, CourseConsts.TitleMinLength.ToString(), CourseConsts.TitleMaxLength.ToString(), ProjectTranslation.Title]);
        }
        public static IRuleBuilderOptions<T, string?> ValidateDifficulty<T>(this IRuleBuilder<T, string?> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .NotEmpty().WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_REQUIRED, arguments: ProjectTranslation.Difficulty]);
        }

        public static IRuleBuilderOptions<T, string?> ValidateDescription<T>(this IRuleBuilder<T, string?> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .NotEmpty().WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_REQUIRED, arguments: ProjectTranslation.Description])
                .Length(CourseConsts.DescriptionMinLength, CourseConsts.DescriptionMaxLength)
                .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_STRING_LENGTH_BETWEEN, CourseConsts.DescriptionMinLength.ToString(), CourseConsts.DescriptionMaxLength.ToString(), ProjectTranslation.Description]);
        }

        public static IRuleBuilderOptions<T, decimal> ValidatePriceInTomans<T>(this IRuleBuilder<T, decimal> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .NotEmpty().WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_REQUIRED, arguments: ProjectTranslation.PriceInTomans])
                .GreaterThan(CourseConsts.PriceInTomansMinLength)
                .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_DATE_GREATER_THAN, CourseConsts.PriceInTomansMinLength.ToString(), ProjectTranslation.PriceInTomans]);
        }


        public static IRuleBuilderOptions<T, string?> ValidateCoverImage<T>(this IRuleBuilder<T, string?> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .MaximumLength(CourseConsts.CoverImageMaxLength)
                .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_STRING_LENGTH_BETWEEN, "0", CourseConsts.CoverImageMaxLength.ToString(), "CoverImage"]);
        }

        public static IRuleBuilderOptions<T, string?> ValidateCoverVideo<T>(this IRuleBuilder<T, string?> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .MaximumLength(CourseConsts.CoverVideoMaxLength)
                .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_STRING_LENGTH_BETWEEN, "0", CourseConsts.CoverVideoMaxLength.ToString(), "CoverVideo"]);
        }

        public static IRuleBuilderOptions<T, string> ValidateHeadings<T>(this IRuleBuilder<T, string> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .MaximumLength(CourseConsts.HeadingMaxLength)
                .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_STRING_LENGTH_BETWEEN, "0", CourseConsts.HeadingMaxLength.ToString(), "Headings"]);
        }

        public static IRuleBuilderOptions<T, int> ValidateTeacherId<T>(this IRuleBuilder<T, int> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .GreaterThan(0).WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_NUMBER_GRATER_THAN, ProjectTranslation.TeacherId, "0", "TeacherId"]);
        }
        public static IRuleBuilderOptions<T, int> ValidateCategoryId<T>(this IRuleBuilder<T, int> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .GreaterThan(0).WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_NUMBER_GRATER_THAN, ProjectTranslation.CategoryId, "0", "CategoryId"]);
        }
        public static IRuleBuilderOptions<T, int> ValidateDurationInHours<T>(this IRuleBuilder<T, int> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .GreaterThan(0).WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_NUMBER_GRATER_THAN, ProjectTranslation.DurationInHours, "0", "DurationInHours"]);

        }

        public static IRuleBuilderOptions<T, DateTime> ValidateTimeOfHolding<T>(this IRuleBuilder<T, DateTime> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .GreaterThan(DateTime.Now).WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_DATE_GREATER_THAN_TO_TODAY, ProjectTranslation.TimeOfHolding]);
        }
        public static IRuleBuilderOptions<T, DateTime> ValidateRegistrationDeadline<T>(this IRuleBuilder<T, DateTime> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
              .GreaterThan(DateTime.Now).WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_DATE_GREATER_THAN_TO_TODAY, ProjectTranslation.RegistrationDeadline]);
        }
    }
}
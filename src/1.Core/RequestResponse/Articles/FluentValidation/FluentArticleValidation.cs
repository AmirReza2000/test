using testi.Core.Resources;
using testi.Core.Resources.Entity;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Articles.FluentValidation
{
    public static class FluentArticleValidation
    {
        public static IRuleBuilderOptions<T, string?> ValidateAuthor<T>(this IRuleBuilder<T, string?> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .NotEmpty().WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_REQUIRED, arguments: "Author"])
                .Length(ArticleConsts.AuthorMinLength, ArticleConsts.AuthorMaxLength)
                .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_STRING_LENGTH_BETWEEN, ArticleConsts.AuthorMinLength.ToString(), ArticleConsts.AuthorMaxLength.ToString(), "Author"]);
        }

        public static IRuleBuilderOptions<T, string?> ValidateName<T>(this IRuleBuilder<T, string?> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .NotEmpty().WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_REQUIRED, arguments: "Name"])
                .Length(ArticleConsts.NameMinLength, ArticleConsts.NameMaxLength)
                .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_STRING_LENGTH_BETWEEN, ArticleConsts.NameMinLength.ToString(), ArticleConsts.NameMaxLength.ToString(), "Name"]);
        }

        public static IRuleBuilderOptions<T, string?> ValidateBody<T>(this IRuleBuilder<T, string?> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .NotEmpty().WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_REQUIRED, arguments: "Body"]);
        }

        public static IRuleBuilderOptions<T, string?> ValidateImage<T>(this IRuleBuilder<T, string?> ruleBuilder, ITranslator translator)
        {
            return ruleBuilder
                .MaximumLength(ArticleConsts.ImageMaxLength)
                .WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_STRING_LENGTH_BETWEEN, "0", ArticleConsts.ImageMaxLength.ToString(), "Image"]);
        }
    }
}

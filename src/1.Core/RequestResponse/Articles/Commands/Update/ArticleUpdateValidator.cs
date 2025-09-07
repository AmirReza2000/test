using testi.Core.RequestResponse.Articles.FluentValidation;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Articles.Commands.Update;

public sealed class ArticleUpdateValidator : AbstractValidator<ArticleUpdateCommand>
{
    public ArticleUpdateValidator(ITranslator translator)
    {
        RuleFor(c => c.Id).GreaterThan(0).WithMessage(translator["Id must be greater than 0"]);
        RuleFor(c => c.Author).ValidateAuthor(translator);
        RuleFor(c => c.Name).ValidateName(translator);
        RuleFor(c => c.Body).ValidateBody(translator);
        RuleFor(c => c.Image).ValidateImage(translator);
    }
}
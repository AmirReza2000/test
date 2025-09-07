using testi.Core.RequestResponse.Articles.FluentValidation;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Articles.Commands.Create;

public sealed class ArticleCreateValidator : AbstractValidator<ArticleCreateCommand>
{
    public ArticleCreateValidator(ITranslator translator)
    {
        RuleFor(c => c.Author).ValidateAuthor(translator);
        RuleFor(c => c.Name).ValidateName(translator);
        RuleFor(c => c.Body).ValidateBody(translator);
        RuleFor(c => c.Image).ValidateImage(translator);
    }
}
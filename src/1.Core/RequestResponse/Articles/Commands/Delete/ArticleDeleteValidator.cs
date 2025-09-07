using FluentValidation;

namespace testi.Core.RequestResponse.Articles.Commands.Delete;

public sealed class ArticleDeleteValidator : AbstractValidator<ArticleDeleteCommand>
{
    public ArticleDeleteValidator()
    {
    }
}
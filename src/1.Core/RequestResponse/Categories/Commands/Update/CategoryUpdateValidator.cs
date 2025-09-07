using testi.Core.RequestResponse.Categories.FluentValidation;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Categories.Commands.Update;

public sealed class CategoryUpdateValidator : AbstractValidator<CategoryUpdateCommand>
{
    public CategoryUpdateValidator(ITranslator translator)
    {
        RuleFor(a => a.Name).ValidateName(translator);
        RuleFor(a => a.CoverImage).NotEmpty();

    }
}
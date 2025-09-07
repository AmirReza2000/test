using testi.Core.RequestResponse.Categories.FluentValidation;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Categories.Commands.Create;

public sealed class CategoryCreateValidator : AbstractValidator<CategoryCreateCommand>
{
    public CategoryCreateValidator(ITranslator translator)
    {
        RuleFor(a => a.Name).ValidateName(translator);
        RuleFor(a => a.CoverImage).NotEmpty();
    }
}
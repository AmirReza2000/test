using FluentValidation;

namespace testi.Core.RequestResponse.Categories.Commands.Delete;

public sealed class CategoryDeleteValidator : AbstractValidator<CategoryDeleteCommand>
{
    public CategoryDeleteValidator()
    {
    }
}
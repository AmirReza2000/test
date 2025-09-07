using testi.Core.RequestResponse.Carts.FluentValidation;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Carts.Commands.Create;

public sealed class CartItemCreateValidator : AbstractValidator<CartItemCreateCommand>
{
    public CartItemCreateValidator(ITranslator translator)
    {

        RuleFor(x => x.CourseId)
            .ValidateCourseId(translator);
    }
}
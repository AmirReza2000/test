using testi.Core.RequestResponse.Carts.FluentValidation;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Carts.Commands.Delete;

public sealed class CartDeleteValidator : AbstractValidator<CartDeleteCommand>
{
    public CartDeleteValidator(ITranslator translator)
    {
        RuleFor(x => x.Id)
            .ValidateCartId(translator);
    }
}
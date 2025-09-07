using testi.Core.RequestResponse.Carts.FluentValidation;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Carts.Commands.Update;

public sealed class CartUpdateValidator : AbstractValidator<CartUpdateCommand>
{
    public CartUpdateValidator(ITranslator translator)
    {
        RuleFor(x => x.Id)
            .ValidateCartId(translator);
    }
}
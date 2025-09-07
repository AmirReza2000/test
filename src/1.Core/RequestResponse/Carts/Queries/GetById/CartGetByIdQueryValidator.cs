using testi.Core.RequestResponse.Carts.FluentValidation;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Carts.Queries.GetById;

public sealed class CartGetByIdQueryValidator : AbstractValidator<CartGetByIdQuery>
{
    public CartGetByIdQueryValidator(ITranslator translator)
    {
        RuleFor(x => x.Id)
            .ValidateCartId(translator);
    }
} 
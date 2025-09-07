using testi.Core.RequestResponse.Carts.FluentValidation;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Carts.Commands.Create;

public sealed class CartCreateValidator : AbstractValidator<CartCreateCommand>
{
    public CartCreateValidator(ITranslator translator)
    {
        // CartCreateCommand is empty, so no validation needed for now
        // If fields are added later, use the validation methods from FluentCartValidation
    }
}
using testi.Core.RequestResponse.Orders.FluentValidation;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Orders.Commands.Create;

public sealed class OrderCreateValidator : AbstractValidator<OrderCreateCommand>
{
    public OrderCreateValidator(ITranslator translator)
    {
        RuleFor(x => x.BusinessId)
            .ValidateBusinessId(translator);
    }
}
using testi.Core.RequestResponse.Orders.FluentValidation;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Orders.Commands.Update;

public sealed class OrderUpdateValidator : AbstractValidator<OrderUpdateCommand>
{
    public OrderUpdateValidator(ITranslator translator)
    {
        RuleFor(x => x.Id)
            .ValidateOrderId(translator);
    }
}
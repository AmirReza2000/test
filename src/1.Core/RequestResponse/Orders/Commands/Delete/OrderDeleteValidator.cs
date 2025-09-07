using testi.Core.RequestResponse.Orders.FluentValidation;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Orders.Commands.Delete;

public sealed class OrderDeleteValidator : AbstractValidator<OrderDeleteCommand>
{
    public OrderDeleteValidator(ITranslator translator)
    {
        RuleFor(x => x.Id)
            .ValidateOrderId(translator);
    }
}
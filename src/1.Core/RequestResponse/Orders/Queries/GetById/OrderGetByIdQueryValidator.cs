using testi.Core.RequestResponse.Orders.FluentValidation;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Orders.Queries.GetById;

public sealed class OrderGetByIdQueryValidator : AbstractValidator<OrderGetByIdQuery>
{
    public OrderGetByIdQueryValidator(ITranslator translator)
    {
        RuleFor(x => x.Id)
            .ValidateOrderId(translator);
    }
} 
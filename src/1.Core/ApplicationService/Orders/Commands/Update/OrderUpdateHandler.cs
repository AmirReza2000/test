using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.Domain.Exceptions;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Utilities;
using testi.Core.Contracts.Orders.Commands;
using testi.Core.Domain.Orders.Entities;
using testi.Core.RequestResponse.Orders.Commands.Update;

namespace testi.Core.ApplicationService.Orders.Commands.Update;

public class OrderUpdateHandler : CommandHandler<OrderUpdateCommand>
{
    private readonly IOrderCommandRepository _commandRepository;

    public OrderUpdateHandler(ZaminServices zaminServices, IOrderCommandRepository commandRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
    }

    public override async Task<CommandResult> Handle(OrderUpdateCommand command)
    {
        Order entity = await _commandRepository.GetAsync(command.Id);

        if (entity is null)
        {
            throw new InvalidEntityStateException("VALIDATION_ERROR_NOT_EXIST", nameof(entity));
        }

        entity.Update(command.ToParameter());

        await _commandRepository.CommitAsync();

        return Ok();
    }
}
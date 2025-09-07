using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.Domain.Exceptions;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Utilities;
using testi.Core.Contracts.Orders.Commands;
using testi.Core.Domain.Orders.Entities;
using testi.Core.RequestResponse.Orders.Commands.Delete;

namespace testi.Core.ApplicationService.Orders.Commands.Delete;

public class OrderDeleteHandler : CommandHandler<OrderDeleteCommand>
{
    private readonly IOrderCommandRepository _commandRepository;

    public OrderDeleteHandler(ZaminServices zaminServices, IOrderCommandRepository commandRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
    }

    public override async Task<CommandResult> Handle(OrderDeleteCommand command)
    {
        Order entity = await _commandRepository.GetAsync(command.Id);

        if (entity is null)
        {
            throw new InvalidEntityStateException("VALIDATION_ERROR_NOT_EXIST", nameof(entity));
        }

        entity.Delete();

        _commandRepository.Delete(entity);

        await _commandRepository.CommitAsync();

        return Ok();
    }
}
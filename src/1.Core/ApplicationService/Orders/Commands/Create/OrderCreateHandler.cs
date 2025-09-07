using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Utilities;
using testi.Core.Contracts.Orders.Commands;
using testi.Core.Domain.Orders.Entities;
using testi.Core.RequestResponse.Orders.Commands.Create;

namespace testi.Core.ApplicationService.Orders.Commands.Create;

public class OrderCreateHandler : CommandHandler<OrderCreateCommand, int>
{
    private readonly IOrderCommandRepository _commandRepository;

    public OrderCreateHandler(ZaminServices zaminServices, IOrderCommandRepository commandRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
    }

    public override async Task<CommandResult<int>> Handle(OrderCreateCommand command)
    {
        Order entity = new(command.ToParameter());

        await _commandRepository.InsertAsync(entity);

        await _commandRepository.CommitAsync();

        return await OkAsync(entity.Id);
    }
}
using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Carts.Commands.Create;

public class PaymentGatewayCreateCommand : ICommand<string>
{
    public int CartId { get; set; }
}

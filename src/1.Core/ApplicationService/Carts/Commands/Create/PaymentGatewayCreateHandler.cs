using testi.Core.Contracts.Carts.Commands;
using testi.Core.Contracts.Orders.Commands;
using testi.Core.Domain.Orders.Entities;
using testi.Core.Domain.Orders.Parameters;
using testi.Core.RequestResponse.Carts.Commands.Create;
using testi.Core.Resources.Utility;
using Microsoft.Extensions.Logging;
using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Utilities;
using ZarinPal.Class;
namespace testi.Core.ApplicationService.Carts.Commands.Create;

public class PaymentGatewayCreateHandler : CommandHandler<PaymentGatewayCreateCommand, string>
{
    private readonly ICartCommandRepository _cartCommandRepository;
    private readonly IOrderCommandRepository _orderCommandRepository;
    private readonly ApplicationSetting _applicationSetting;
    private readonly Payment _payment;
    private readonly ILogger<PaymentGatewayCreateHandler> _logger;
    public PaymentGatewayCreateHandler(ZaminServices zaminServices, ICartCommandRepository cartCommandRepository, IOrderCommandRepository orderCommandRepository, ApplicationSetting applicationSetting, ILogger<PaymentGatewayCreateHandler> logger)
        : base(zaminServices)
    {
        var expose = new Expose();
        _payment = expose.CreatePayment();
        _cartCommandRepository = cartCommandRepository;
        _orderCommandRepository = orderCommandRepository;
        _applicationSetting = applicationSetting;
        _logger = logger;
    }

    public override async Task<CommandResult<string>> Handle(PaymentGatewayCreateCommand command)
    {
        var userIdStr = _zaminServices.UserInfoService.UserId();
        var userId = int.Parse(userIdStr);

        var cart = await _cartCommandRepository.GetGraphAsync(command.CartId);

        if (cart == null || cart.UserId != userId || !cart.Items.Any())
        {
            result.AddMessage("سبد خرید یافت نشد.");
            return await ResultAsync(null, Zamin.Core.RequestResponse.Common.ApplicationServiceStatus.NotFound);
        }


        _cartCommandRepository.BeginTransaction();

        var order = new Order(new OrderCreateParameter(RefId: null, HasAdminNotified: false, userId));

        order.User = cart.User;

        decimal priceTotal = 0;

        foreach (var item in cart.Items)
        {
            priceTotal = +item.Course.PriceInTomans;
            var orderItem = new OrderItem(new OrderItemCreateParameter(OrderId: order.Id, CourseId: item.CourseId, PriceAtPurchase: item.Course.PriceInTomans));
            order.AddItem(orderItem);
        }

        try
        {
            await _orderCommandRepository.InsertAsync(order);

            _cartCommandRepository.Delete(cart);

            await _cartCommandRepository.CommitAsync();
            //var dtoRequest = (object)new DtoRequest()
            //{
            //    Mobile = cart.User.PhoneNumber,
            //    CallbackUrl = _applicationSetting.PaymentSetting.CallbackURL,
            //    Description = _applicationSetting.PaymentSetting.Description,
            //    Amount = ((int)priceTotal),
            //    MerchantId = _applicationSetting.PaymentSetting.MerchantID
            //};
            //var paymentRequest = await _payment.Request(data: dtoRequest, mode: Payment.Mode.sandbox);
            //if (paymentRequest.Status != 100)
            //{
            //    _cartCommandRepository.RollbackTransaction();
            //    _logger.LogError("error in payment request .status code zarinpal : " + paymentRequest.Status + "   massage: " + paymentRequest.Errors.ToString());
            //    result.AddMessage("هنگام اتصال به درگاه پرداخت خطایی رخ داد.");
            //    return await ResultAsync(null, ApplicationServiceStatus.InvalidDomainState);
            //}
            _cartCommandRepository.CommitTransaction();
            //return await OkAsync($"https://sandbox.zarinpal.com/pg/StartPay/{paymentRequest.Authority}");
            //باید Authority را در جدول سفارش ذخیره کنی تا بتونی در اعبارسنجی باهاش سفارش رو پیدا کنی و سفارش رو ببندی
            return await OkAsync($"https://sandbox.zarinpal.com/pg/StartPay/paymentRequest.Authority");
        }
        catch (Exception ex)
        {
            _cartCommandRepository.RollbackTransaction();
            throw ex;
        }
    }
}
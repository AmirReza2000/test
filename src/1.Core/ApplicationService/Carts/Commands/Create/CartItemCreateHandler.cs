using testi.Core.Contracts.Carts.Commands;
using testi.Core.Contracts.Courses.Queries;
using testi.Core.Contracts.Orders.Queries;
using testi.Core.Domain.Carts.Entities;
using testi.Core.Domain.Carts.Parameters;
using testi.Core.RequestResponse.Carts.Commands.Create;
using testi.Core.Resources;
using testi.Core.Resources.Messages;
using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Core.RequestResponse.Common;
using Zamin.Utilities;

namespace testi.Core.ApplicationService.Carts.Commands.Create;

public class CartItemCreateHandler : CommandHandler<CartItemCreateCommand, int>
{
    private readonly ICartCommandRepository _commandRepository;
    private readonly ICourseQueryRepository _courseQueryRepository;
    private readonly IOrderQueryRepository _orderQueryRepository;
    public CartItemCreateHandler(ZaminServices zaminServices, ICartCommandRepository commandRepository, ICourseQueryRepository courseQueryRepository, IOrderQueryRepository orderQueryRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
        _courseQueryRepository = courseQueryRepository;
        _orderQueryRepository = orderQueryRepository;
    }

    public override async Task<CommandResult<int>> Handle(CartItemCreateCommand command)
    {


        var isExistcourse = await _courseQueryRepository.IsExist(command.CourseId);

        if (!isExistcourse)
        {
            var errorMessage = string.Format
               (format: Errors.AlreadyExists,
               arg0: DataDictionary.Course);

            result.AddMessage(errorMessage);
            result.Status = ApplicationServiceStatus.InvalidDomainState;
            return result;
        }
        string userIdStr = _zaminServices.UserInfoService.UserId();
        int userId;
        if (!int.TryParse(userIdStr, out userId))
        {
            result.AddMessage("خطایی در اضافه کردن به سبد پیش آمد");
            result.Status = ApplicationServiceStatus.InvalidDomainState;
            return result;
        }

        var isExistCourseInOrders = await _orderQueryRepository.IsExistCourseInOrders(courseId: command.CourseId, userId: userId);

        if (isExistCourseInOrders)
        {
            result.AddMessage("این دوره قبلا خریداری شده است.");
            result.Status = ApplicationServiceStatus.InvalidDomainState;
            return result;
        }
        var cart = await _commandRepository.GetByUserIdAsync(userId);

        if (cart == null || cart.IsCompleted == true)
        {
            cart = new Cart(new(userId));
            _commandRepository.Insert(cart);
            await _commandRepository.CommitAsync();
        }

        if (cart.Items.Any(a => a.CourseId == command.CourseId))
        {
            result.AddMessage("این دوره قبلا به سبد خرید اضافه شده است.");
            result.Status = ApplicationServiceStatus.InvalidDomainState;
            return result;
        }

        CartItem item = new CartItem(new CartItemCreateParameter(cart.Id, command.CourseId));

        cart.AddItem(item);

        await _commandRepository.CommitAsync();

        return await OkAsync(item.Id);
    }
}
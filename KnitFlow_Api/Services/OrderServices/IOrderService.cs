using KnitFlow_Api.Dtos.OrderDto;

namespace KnitFlow_Api.Services.OrderServices
{
    public interface IOrderService
    {
        Task<(bool Success, string Message, long? OrderNo)> CreateOrderAsync(CreateOrderDto dto, long CreatedByUserId);
    }
}

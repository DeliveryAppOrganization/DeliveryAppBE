using Delivery.Model.DTO;

namespace Delivery.Services.Interfaces
{
    public interface IOrderService
    {
        Task<List<OrderDTO>> GetAllAsync();
        Task ConfirmOrder(string number);
    }
}

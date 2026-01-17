using Delivery.Model.DTO;

namespace Delivery.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserDTO> GetUserData();
    }
}

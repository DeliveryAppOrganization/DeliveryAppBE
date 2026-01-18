using AutoMapper;
using Delivery.DAL.EF;
using Delivery.Model.DTO;
using Delivery.Model.Entities;
using Delivery.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Delivery.Services.Services
{
    public class UserSerwice : BaseService, IUserService
    {
        public UserSerwice(AppDbContext dbContext, UserManager<AppUser> userManager, IMapper mapper, IUserContextService userContextService) : base(dbContext, userManager, mapper, userContextService) { }

        public async Task<UserDTO> GetUserData()
        {
            var userId = _userContextService.GetUserId();
            if (userId == null)
                throw new UnauthorizedAccessException("The user is not authenticated.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                throw new UnauthorizedAccessException("The authenticated user could not be found.");

            UserDTO userDTO = _mapper.Map<UserDTO>(user);

            return userDTO;
        }
    }
}

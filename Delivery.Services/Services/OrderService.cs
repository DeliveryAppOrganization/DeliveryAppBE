using AutoMapper;
using Delivery.DAL.EF;
using Delivery.Model.DTO;
using Delivery.Model.Entities;
using Delivery.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Delivery.Services.Services
{
    public class OrderService : BaseService, IOrderService
    {
        public OrderService(AppDbContext dbContext, IUserContextService userContextService, UserManager<AppUser> userManager, IMapper mapper) : base(dbContext, userManager, mapper, userContextService) { }

        public async Task ConfirmOrder(string number)
        {
            var order = await _dbContext.Order.FirstOrDefaultAsync(o => o.Number == number);
            if (order == null)
            {
                throw new Exception("Order not found");
            }
            order.Confirmed = true;
            _dbContext.Order.Update(order);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<OrderDTO>> GetAllAsync()
        {
            var orders = await _dbContext.Order.Where(o => o.AppUserId == _userContextService.GetUserId()).ToListAsync();
            return orders == null ? new List<OrderDTO>() : _mapper.Map<List<OrderDTO>>(orders);
        }
    }
}

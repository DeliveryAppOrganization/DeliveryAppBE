using Delivery.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Delivery.WebAPI.Controllers
{
    [Route("api/")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet("orders")]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                return Ok(await _orderService.GetAllAsync());
            }
            catch(Exception ex) {
                return BadRequest(ex);
            }
        }

        [HttpPost("confirm")]
        [Authorize]
        public async Task<IActionResult> ConfirmOrder(string number)
        {
            try
            {
                await _orderService.ConfirmOrder(number);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
    }
}

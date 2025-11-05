using Ecommerce.SharedLibrary.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderApi.Application.DTOs;
using OrderApi.Application.DTOs.Conversions;
using OrderApi.Application.Interfaces;
using OrderApi.Application.Services;

namespace OrderApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController(IOrder orderRepo, IOrderService orderService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDTO>>> GetOrders()
        {
            var orders = await orderRepo.GetAllAsync();
            if (!orders.Any()) return NotFound("No order found in the database");

            var (_, orderList) = OrderConversion.FromEntity(null, orders);
            return !orderList!.Any() ? NotFound() : Ok(orderList);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderDTO>> GetOrderById(int id)
        {
            var order = await orderRepo.FindByIdAsync(id);
            if (order is null) return NotFound(null);

            var (convertedOrder, _) = OrderConversion.FromEntity(order, null);

            return Ok(convertedOrder);
        }

        [HttpGet("client/{clientId:int}")]
        public async Task<ActionResult<IEnumerable<OrderDTO>>> GetClientOrders(int clientId)
        {
            if (clientId <= 0) return BadRequest("Invalid client data");

            var orders = await orderService.GetOrdersByClientId(clientId);
            return !orders.Any() ? NotFound(null) : Ok(orders);
        }

        [HttpGet("details/{orderId:int}")]
        public async Task<ActionResult<OrderDetailDTO>> GetOrderDetails(int orderId)
        {
            if (orderId <= 0) return BadRequest("Invalid order data");
            var orderDetail = await orderService.GetOrderDetails(orderId);
            if (orderDetail is null || orderDetail.OrderId <= 0)
                return NotFound("Order detail not found");

            return Ok(orderDetail);
        }

        [HttpPost]
        public async Task<ActionResult<Response>> CreateOrder(OrderDTO orderDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest("Incomplete data submitted");

            var convertedOrder = OrderConversion.ToEntity(orderDTO);
            var response = await orderRepo.CreateAsync(convertedOrder);
            return response.Flag ? Ok(response) : BadRequest(response);
        }

        [HttpPut]
        public async Task<ActionResult<Response>> UpdateOrder(OrderDTO orderDTO)
        {
            var convertedOrder = OrderConversion.ToEntity(orderDTO);
            var response = await orderRepo.UpdateAsync(convertedOrder);

            return response.Flag ? Ok(response) : BadRequest(response);
        }

        [HttpDelete]
        public async Task<ActionResult<Response>> DeleteOrder(OrderDTO orderDTO)
        {
            var convertedOrder = OrderConversion.ToEntity(orderDTO);
            var response = await orderRepo.DeleteAsync(convertedOrder);
            return response.Flag ? NotFound(response) : Ok(response);
        }
    }
}

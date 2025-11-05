using OrderApi.Application.DTOs;
using OrderApi.Application.DTOs.Conversions;
using OrderApi.Application.Interfaces;
using Polly.Registry;
using System.Net.Http.Json;

namespace OrderApi.Application.Services
{
    public class OrderService(IOrder orderRepo, HttpClient httpClient, ResiliencePipelineProvider<string> resiliencePipeline) : IOrderService
    {
        public async Task<ProductDTO> GetProduct(int productId)
        {
            var response = await httpClient.GetAsync($"/api/products/{productId}");
            if (!response.IsSuccessStatusCode) return null!;

            var product = await response.Content.ReadFromJsonAsync<ProductDTO>();
            return product is null ? null! : product;
        }

        public async Task<AppUserDTO> GetUser(int userId)
        {
            var response = await httpClient.GetAsync($"/api/authentication/{userId}");
            if (!response.IsSuccessStatusCode) return null!;

            var user = await response.Content.ReadFromJsonAsync<AppUserDTO>();
            return user is null ? null! : user;
        }
        public async Task<OrderDetailDTO> GetOrderDetails(int orderId)
        {
            var order = await orderRepo.FindByIdAsync(orderId);
            if (order is null || order!.Id <= 0) return null!;

            var retryPipeline = resiliencePipeline.GetPipeline("retry-pipeline");

            var productDTO = await retryPipeline.ExecuteAsync(async token => await GetProduct(order.ProductId));

            var appUserDTO = await retryPipeline.ExecuteAsync(async token => await GetUser(order.ClientId));

            if (productDTO is null || appUserDTO is null) return null!;

            return new OrderDetailDTO(
                orderId,
                productDTO.Id,
                appUserDTO.Id,
                appUserDTO.Name,
                appUserDTO.Email,
                appUserDTO.Address,
                appUserDTO.PhoneNumber,
                productDTO.Name,
                productDTO.Price,
                productDTO.Price * order.PurcharseQuantity,
                order.PurcharseQuantity,
                order.OrderedDate
                );
        }

        public async Task<IEnumerable<OrderDTO>> GetOrdersByClientId(int clientId)
        {
            var orders = await orderRepo.GetOrdersAsync(o => o.ClientId == clientId);

            if (!orders.Any()) return null!;

            var (_, ordersDTO) = OrderConversion.FromEntity(null, orders);

            return ordersDTO!;
        }
    }
}

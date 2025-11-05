using OrderApi.Domain.Entities;

namespace OrderApi.Application.DTOs.Conversions
{
    public static class OrderConversion
    {
        public static Order ToEntity(OrderDTO order) => new()
        {
            Id = order.Id,
            ClientId = order.ClientId,
            ProductId = order.ProductId,
            OrderedDate = order.OrderedDate,
            PurcharseQuantity = order.PurchaseQuantity
        };

        public static (OrderDTO?, IEnumerable<OrderDTO>?) FromEntity(Order? order, IEnumerable<Order>? orders)
        {
            if (order is not null || orders is null)
            {
                var singleOrder = new OrderDTO(
                                            order!.Id,
                                            order.ProductId,
                                            order.ClientId,
                                            order.PurcharseQuantity,
                                            order.OrderedDate);
                return (singleOrder, null);
            }

            if (order is null || orders is not null)
            {
                var orderList = orders.Select(order => new OrderDTO(
                                                        order!.Id,
                                                        order.ProductId,
                                                        order.ClientId,
                                                        order.PurcharseQuantity,
                                                        order.OrderedDate));
                return (null, orderList);
            }

            return (null, null);
        }
    }
}

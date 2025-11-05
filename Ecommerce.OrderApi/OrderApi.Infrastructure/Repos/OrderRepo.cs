using Ecommerce.SharedLibrary.Logs;
using Ecommerce.SharedLibrary.Responses;
using Microsoft.EntityFrameworkCore;
using OrderApi.Application.Interfaces;
using OrderApi.Domain.Entities;
using OrderApi.Infrastructure.Data;
using System.Linq.Expressions;

namespace OrderApi.Infrastructure.Repos
{
    public class OrderRepo(OrderDbContext context) : IOrder
    {
        public async Task<Response> CreateAsync(Order order)
        {
            try
            {
                var orderToCreate = context.Orders.Add(order).Entity;
                await context.SaveChangesAsync();
                return orderToCreate.Id > 0 ? new Response(true, "Order placed successfully") :
                    new Response(false, "Error occurred while placing the order");

            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);

                return new Response(false, "Something went wrong, please try again");
            }
        }

        public async Task<Response> DeleteAsync(Order order)
        {
            try
            {
                var orderToDelete = await FindByIdAsync(order.Id);
                if (orderToDelete is null)
                    return new Response(false, "Order is not found");

                context.Orders.Remove(orderToDelete);
                await context.SaveChangesAsync();

                return new Response(true, "Order deleted successfully");
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);

                return new Response(false, "Something went wrong, please try again");
            }
        }

        public async Task<Order?> FindByIdAsync(int id)
        {
            try
            {
                var order = await context.Orders.FindAsync(id);
                return order;
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);

                throw new Exception("Something went wrong, please try again");
            }
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            try
            {
                var orderList = await context.Orders.AsNoTracking().ToListAsync();
                return orderList is null ? null! : orderList;
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);

                throw new Exception("Something went wrong, please try again");
            }
        }

        public async Task<Order> GetByAsync(Expression<Func<Order, bool>> predicate)
        {
            try
            {
                var order = await context.Orders.Where(predicate).FirstOrDefaultAsync();
                return order is null ? null! : order;
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);

                throw new Exception("Something went wrong, please try again");
            }
        }

        public async Task<IEnumerable<Order>> GetOrdersAsync(Expression<Func<Order, bool>> predicate)
        {
            try
            {
                var orders = await context.Orders.Where(predicate).ToListAsync();
                return orders is null ? null! : orders;
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);

                throw new Exception("Something went wrong, please try again");
            }
        }

        public async Task<Response> UpdateAsync(Order order)
        {
            try
            {
                var orderToUpdate = await FindByIdAsync(order.Id);
                if (orderToUpdate is null)
                    return new Response(false, "Order not found");

                orderToUpdate.ClientId = order.ClientId;
                orderToUpdate.ProductId = order.ProductId;
                orderToUpdate.OrderedDate = order.OrderedDate;
                orderToUpdate.PurcharseQuantity = order.PurcharseQuantity;

                context.Orders.Update(orderToUpdate);
                await context.SaveChangesAsync();

                return new Response(true, "Order updated successfully");
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);

                return new Response(false, "Something went wrong, please try again");
            }
        }
    }
};

using Ecommerce.SharedLibrary.Logs;
using Ecommerce.SharedLibrary.Responses;
using Microsoft.EntityFrameworkCore;
using ProductApi.Application.Interface;
using ProductApi.Domain.Entities;
using ProductApi.Infrastructure.Data;
using System.Linq.Expressions;

namespace ProductApi.Infrastructure.Repo
{
    public class ProductRepo(ProductDbContext context) : IProductRepo
    {
        public async Task<Response> CreateAsync(Product product)
        {
            try
            {
                var productToCreate = await GetByAsync(_ => _.Name!.Equals(product.Name));
                if (productToCreate is not null && !string.IsNullOrEmpty(productToCreate.Name))
                    return new Response(false, $"{product.Name} has been added already");

                var productedCreated = context.Products.Add(product).Entity;
                await context.SaveChangesAsync();

                if (productedCreated is not null && productedCreated.Id > 0)
                    return new Response(true, $"{product.Name} added to database successfully");
                else
                    return new Response(false, $"Error occurred while adding {product.Name}");
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);

                return new Response(false, $"Error occurred adding new product, {ex}");
            }
        }

        public async Task<Response> DeleteAsync(Product product)
        {
            try
            {
                var productToDelete = await FindByIdAsync(product.Id);

                if (productToDelete is null)
                {
                    return new Response(false, $"{product.Name} not found");
                }

                context.Products.Remove(productToDelete);
                await context.SaveChangesAsync();
                return new Response(true, $"{product.Name} is deleted successfully");
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);

                return new Response(false, "Error occurred deleting the product");
            }
        }

        public async Task<Product> FindByIdAsync(int id)
        {
            try
            {
                var product = await context.Products.FindAsync(id);

                return product is null ? null! : product;
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);

                throw new Exception("An error occurred while fetching the product");
            }
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            try
            {
                var products = await context.Products.AsNoTracking().ToListAsync();

                return products is null ? throw new Exception("No products are found") : products;
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);

                throw new Exception("An error occurred while fetching products");
            }
        }

        public async Task<Product> GetByAsync(Expression<Func<Product, bool>> predicate)
        {
            try
            {
                var product = await context.Products.Where(predicate).FirstOrDefaultAsync();

                return product is null ? null! : product;
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);

                throw new Exception("An error occurred while retrieving the product");
            }
        }

        public async Task<Response> UpdateAsync(Product product)
        {
            try
            {
                var productToUpdate = await FindByIdAsync(product.Id);

                if (productToUpdate is null)
                    return new Response(false, $"{product.Name} is not found");

                productToUpdate.Name = product.Name;
                productToUpdate.Price = product.Price;
                productToUpdate.Quantity = product.Quantity;

                context.Products.Update(productToUpdate);
                await context.SaveChangesAsync();

                return new Response(true, $"{product.Name} is successully updated");
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);

                return new Response(false, "An error occurred while updating the product");
            }
        }
    }
}

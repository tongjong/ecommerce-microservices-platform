using ProductApi.Domain.Entities;
using ProductApi.DTOs;

namespace ProductApi.Application.DTOs.Conversions
{
    public static class ProductConversion
    {
        public static Product ToEntity(ProductDTO product) => new()
        {
            Id = product.Id,
            Name = product.Name,
            Quantity = product.Quantity,
            Price = product.Price,
        };

        public static (ProductDTO?, IEnumerable<ProductDTO>?) FromEntity(Product product, IEnumerable<Product>? products)
        {
            if (product is not null || products is null)
            {
                var singleProduct = new ProductDTO
                    (
                        product!.Id,
                        product.Name!,
                        product.Quantity,
                        product.Price
                    );

                return (singleProduct, null);
            }

            if (product is null || products is not null)
            {
                var productList = products.Select(p =>
                new ProductDTO
                    (
                        p.Id,
                        p.Name!,
                        p.Quantity,
                        p.Price
                    )
                ).ToList();

                return (null, productList);
            }

            return (null, null);
        }
    }
}

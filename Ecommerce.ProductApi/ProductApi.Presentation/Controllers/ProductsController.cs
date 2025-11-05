using Ecommerce.SharedLibrary.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductApi.Application.DTOs.Conversions;
using ProductApi.Application.Interface;
using ProductApi.Domain.Entities;
using ProductApi.DTOs;

namespace ProductApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IProductRepo repo) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> GetProducts()
        {
            var products = await repo.GetAllAsync();
            if (!products.Any())
                return NotFound("No products are found");

            var (_, list) = ProductConversion.FromEntity(null!, products);
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDTO>> GetProductById(int id)
        {
            var product = await repo.FindByIdAsync(id);

            if (product is null) return NotFound("product is not found");

            var (_product, _) = ProductConversion.FromEntity(product, null);

            return Ok(_product);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Response>> CreateProduct(ProductDTO product)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var convertedProduct = ProductConversion.ToEntity(product);
            var response = await repo.CreateAsync(convertedProduct);

            return response.Flag ? Ok(response) : BadRequest(response);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Response>> UpdateProduct(ProductDTO product)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var convertedProduct = ProductConversion.ToEntity(product);
            var response = await repo.UpdateAsync(convertedProduct);

            return response.Flag ? Ok(response) : BadRequest(response);
        }

        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Response>> DeleteProduct(Product product)
        {
            var response = await repo.DeleteAsync(product);

            return response.Flag ? Ok(response) : BadRequest(response);
        }
    }
}

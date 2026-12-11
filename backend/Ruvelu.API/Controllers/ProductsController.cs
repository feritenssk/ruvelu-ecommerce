using Microsoft.AspNetCore.Mvc;
using Ruvelu.API.Dtos.Products;
using Ruvelu.API.Mappings;
using Ruvelu.Core.Interfaces;

namespace Ruvelu.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepository;

        public ProductsController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productRepository.GetAllAsync();
            var response = products.Select(p => p.ToResponseDto());
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return Problem(detail: "Ürün bulunamadı.", statusCode: StatusCodes.Status404NotFound);
            }
            return Ok(product.ToResponseDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductDto dto)
        {
            var product = dto.ToEntity();
            await _productRepository.AddAsync(product);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product.ToResponseDto());
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateProductDto dto)
        {
            var existingProduct = await _productRepository.GetByIdAsync(id);
            if (existingProduct == null)
            {
                return Problem(detail: "Ürün bulunamadı.", statusCode: StatusCodes.Status404NotFound);
            }

            dto.ApplyTo(existingProduct);
            await _productRepository.UpdateAsync(existingProduct);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return Problem(detail: "Ürün bulunamadı.", statusCode: StatusCodes.Status404NotFound);
            }
            await _productRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}
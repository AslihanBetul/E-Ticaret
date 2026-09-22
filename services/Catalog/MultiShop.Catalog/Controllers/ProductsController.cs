
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiShop.Catalog.Dtos.ProductDTO;
using MultiShop.Catalog.Services.ProductServices;

namespace MultiShop.Catalog.Controllers
{

    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {

        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> ProductList()
        {
            var products = await _productService.GetAllProductAsync();
            return Ok(products);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(string id)
        {
            var category = await _productService.GetProductByIdAsync(id);

            return Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDTO dto)
        {
            await _productService.CreateProductAsync(dto);
            return Ok("Ürün başarıyla eklendi");

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(string id)
        {
            await _productService.DeleteProductAsync(id);
            return Ok("Ürün başarıyla silindi");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(string id, UpdateProductDTO dto)
        {
            if (dto == null)
                return BadRequest("Dto alanı boş olamaz");

            var category = await _productService.GetProductByIdAsync(id);
            if (category == null)
                return NotFound("ürün bulunamadı");

            dto.ProductID = id;
            await _productService.UpdateProductAsync(dto);
            return Ok("ürün başarıyla güncellendi");

        }
        [HttpGet("ProductListWithCategory")]
        public async Task<IActionResult> ProductListWithCategory()
        {
            var products = await _productService.GetProductsWithCategoryAsync();
            return Ok(products);
        }


        [HttpGet("ProductListWithCategoryByCategoryId")]
        public async Task<IActionResult> ProductListWithCategoryByCategoryId(string id)
        {
            var products = await _productService.GetProductsWithCategoryByCategoryIdAsync(id);
            return Ok(products);
        }

    }
}












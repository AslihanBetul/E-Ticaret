
using Microsoft.AspNetCore.Mvc;
using MultiShop.Catalog.Dtos.ProductDetailDTO;
using MultiShop.Catalog.Dtos.ProductImageDTO;
using MultiShop.Catalog.Services.ProductDetDetailServices;

namespace MultiShop.Catalog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductDetailDetails : ControllerBase
    {


        private readonly IProductDetailService _ProductDetailService;

        public ProductDetailDetails(IProductDetailService productDetailService)
        {
            _ProductDetailService = productDetailService;
        }

        [HttpGet]
        public async Task<IActionResult> ProductDetailList()
        {
            var ProductDetails = await _ProductDetailService.GetAllProductDetAsync();
            return Ok(ProductDetails);
        }


        [HttpGet("{id}")]  // kontrol 
        public async Task<IActionResult> GetProductDetailById(string id)
        {
            var category = await _ProductDetailService.GetProductDetByIdAsync(id);

            return Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProductDetail(CreateProductDetDTO dto)
        {
            await _ProductDetailService.CreateProductDetAsync(dto);
            return Ok("Ürün detayı başarıyla eklendi");

        }

        [HttpDelete]
        public async Task<IActionResult> DeleteProductDetail(string id)
        {
            await _ProductDetailService.DeleteProductDetAsync(id);
            return Ok("Ürün detayı başarıyla silindi");
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProductDetail(string id, UpdateProductDetDTO dto)
        {
            if (dto == null)
                return BadRequest("Dto alanı boş olamaz");

            var category = await _ProductDetailService.GetProductDetByIdAsync(id);
            if (category == null)
                return NotFound("ürün detayı bulunamadı");

            dto.ProductDetailID = id;
            await _ProductDetailService.UpdateProductDetAsync(dto);
            return Ok("ürün detayı başarıyla güncellendi");
        }

        [HttpGet("GetProductDetailByProductId")]                      // yeni eklenen
        public async Task<IActionResult> GetProductDetailByProductId(string id)
        {
            var category = await _ProductDetailService.GetByProductIdProductDetailAsync(id);

            return Ok(category);
        }






    }
}

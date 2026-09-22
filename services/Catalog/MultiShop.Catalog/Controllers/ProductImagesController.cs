using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MultiShop.Catalog.Dtos.CategoryDTO;
using MultiShop.Catalog.Dtos.ProductImageDTO;
using MultiShop.Catalog.Services.ProductImageServices;



namespace MultiShop.Catalog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductImagesController : ControllerBase
    {
        private readonly IProductImageService _ProductImgService;

        public ProductImagesController(IProductImageService productImgService)
        {
            _ProductImgService = productImgService;
        }

        [HttpGet]
        public async Task<IActionResult> ProductImgList()
        {
            var productimg = await _ProductImgService.GetAllProductImgAsync();
            return Ok(productimg);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductImgById(string id)
        {
            var ProductImg = await _ProductImgService.GetProductImgByIdAsync(id);

            return Ok(ProductImg);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProductImg(CreateProductImgDTO dto)
        {
            await _ProductImgService.CreateProductImgAsync(dto);
            return Ok("Ürün resmi başarıyla eklendi");

        }

        [HttpDelete]
        public async Task<IActionResult> DeleteProductImg(string id)
        {
            await _ProductImgService.DeleteProductImgAsync(id);
            return Ok("Ürün resmi başarıyla silindi");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProductImage(string id, UpdateProductImgDTO dto)
        {
            if (dto == null)
                return BadRequest("Dto alanı boş olamaz");

            var category = await _ProductImgService.GetProductImgByIdAsync(id);
            if (category == null)
                return NotFound("ürün resmi bulunamadı");

            dto.ProductImageID = id;
            await _ProductImgService.UpdateProductImgAsync(dto);
            return Ok("ürün resmi başarıyla güncellendi");
        }

        [HttpGet("ProductImagesByProductId/{id}")]
        public async Task<IActionResult> ProductImagesByProductId(string id)
        {
            var productimg = await _ProductImgService.GetByProductIdProductImageAsync(id);
            return Ok(productimg);
        }


    }
}

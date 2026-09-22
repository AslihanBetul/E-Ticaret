using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MultiShop.Catalog.Dtos.BrandDtos;
using MultiShop.Catalog.Services.BrandServices;

namespace MultiShop.Catalog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandsController : ControllerBase
    {


        private readonly IBrandService _brandService;

        public BrandsController(IBrandService brandService)
        {
            _brandService = brandService;
        }


        [HttpGet]
        public async Task<IActionResult> BrandList()
        {
            var features = await _brandService.GetAllBrandsAsync();
            return Ok(features);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetBrandById(string id)
        {
            var Brand = await _brandService.GetBrandByIdAsync(id);
            if (Brand == null)
                return NotFound("Marka bulunamadı");

            return Ok(Brand);
        }


        [HttpPost]
        public async Task<IActionResult> CreateBrand(CreateBrandDto dto)
        {
            if (dto == null)
                return BadRequest("Dto alanı boş olamaz");

            await _brandService.CreateBrandAsync(dto);
            return Ok("Marka başarıyla eklendi");
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBrand(string id)
        {
            var Brand = await _brandService.GetBrandByIdAsync(id);
            if (Brand == null)
                return NotFound("Marka  bulunamadı");

            await _brandService.DeleteBrandAsync(id);
            return Ok("Marka  başarıyla silindi");
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBrand(string id, UpdateBrandDto dto)
        {
            if (dto == null)
                return BadRequest("Dto alanı boş olamaz");

            var Brand = await _brandService.GetBrandByIdAsync(id);
            if (Brand == null)
                return NotFound("Marka  bulunamadı");

            dto.BrandId = id;
            await _brandService.UpdateBrandAsync(dto);
            return Ok("Marka başarıyla güncellendi");
        }
    }
}

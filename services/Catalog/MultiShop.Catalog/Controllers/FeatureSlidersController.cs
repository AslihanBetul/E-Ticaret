using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiShop.Catalog.Dtos.FeatureSliderDTO;
using MultiShop.Catalog.Services. FeatureSliderServices;

namespace MultiShop.Catalog.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class FeatureSlidersController : Controller
    {
        private readonly IFeatureSliderService _featureSliderService;

        public FeatureSlidersController(IFeatureSliderService FeatureSliderService)
        {
            _featureSliderService = FeatureSliderService;
        }

        // GET: api/categories
        [HttpGet]
        public async Task<IActionResult>  FeatureSliderList()
        {
            var categories = await _featureSliderService.GetAllFeatureSlidersAsync();
            return Ok(categories);
        }

        // GET: api/categories/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFeatureSliderById(string id)
        {
            var FeatureSlider = await _featureSliderService.GetFeatureSliderByIdAsync(id);
            if (FeatureSlider == null)
                return NotFound(" bulunamadı");

            return Ok(FeatureSlider);
        }

        // POST: api/categories
        [HttpPost]
        public async Task<IActionResult> CreateFeatureSlider(CreateFeatureSliderDto dto)
        {
            if (dto == null)
                return BadRequest("Dto alanı boş olamaz");

            await _featureSliderService.CreateFeatureSliderAsync(dto);
            return Ok("Öne Çıkan görsel başarıyla eklendi");
        }

        // DELETE: api/categories/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFeatureSlider(string id)
        {
            var category = await _featureSliderService.GetFeatureSliderByIdAsync(id);
            if (category == null)
                return NotFound("Öne Çıkan görsel bulunamadı");

            await _featureSliderService.DeleteFeatureSliderAsync(id);
            return Ok(" Öne Çıkan görsel başarıyla silindi");
        }

        // PUT: api/categories/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFeatureSlider(string id, UpdateFeatureSliderDto dto)
        {
            dto.FeatureSliderId = id;
            await _featureSliderService.UpdateFeatureSliderAsync(dto);
            return Ok("Öne Çıkan Görsel başarıyla güncellendi.");
        }
    }
}

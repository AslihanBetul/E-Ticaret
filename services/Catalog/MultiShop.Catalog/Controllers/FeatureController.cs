using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MultiShop.Catalog.Dtos.FeatureDtos;
using MultiShop.Catalog.Services.FeatureServices;

namespace MultiShop.Catalog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeatureController : ControllerBase
    {
        private readonly IFeatureService _featureService;

        public FeatureController(IFeatureService featureService)
        {
            _featureService = featureService;
        }

  
        [HttpGet]
        public async Task<IActionResult> FeatureList()
        {
            var features = await _featureService.GetAllFeaturesAsync();
            return Ok(features);
        }

       
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFeatureById(string id)
        {
            var category = await _featureService.GetFeatureByIdAsync(id);
            if (category == null)
                return NotFound("Öne Çıkanlar bulunamadı");

            return Ok(category);
        }

      
        [HttpPost]
        public async Task<IActionResult> CreateFeature(CreateFeatureDto dto)
        {
            if (dto == null)
                return BadRequest("Dto alanı boş olamaz");

            await _featureService.CreateFeatureAsync(dto);
            return Ok("Öne Çıkanlar başarıyla eklendi");
        }

  
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFeature(string id)
        {
            var category = await _featureService.GetFeatureByIdAsync(id);
            if (category == null)
                return NotFound("Öne Çıkanlar  bulunamadı");

            await _featureService.DeleteFeatureAsync(id);
            return Ok("Öne Çıkanlar  başarıyla silindi");
        }

   
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFeature(string id, UpdateFeatureDto dto)
        {
            if (dto == null)
                return BadRequest("Dto alanı boş olamaz");

            var category = await _featureService.GetFeatureByIdAsync(id);
            if (category == null)
                return NotFound("Öne Çıkanlar  bulunamadı");

            dto.FeatureId = id;
            await _featureService.UpdateFeatureAsync(dto);
            return Ok("Öne Çıkanlar  başarıyla güncellendi");
        }
    }
}

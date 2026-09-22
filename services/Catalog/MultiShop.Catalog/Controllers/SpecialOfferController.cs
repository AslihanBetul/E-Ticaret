using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MultiShop.Catalog.Dtos.SpecialOfferDtos;
using MultiShop.Catalog.Services.SpecialOfferServices;

namespace MultiShop.Catalog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpecialOfferController : ControllerBase
    {

        private readonly ISpecialOfferService _specialOfferService;

        public SpecialOfferController(ISpecialOfferService specialOfferService)
        {
            _specialOfferService = specialOfferService;
        }

        // GET: api/categories
        [HttpGet]
        public async Task<IActionResult> SpecialOfferList()
        {
            var categories = await _specialOfferService.GetAllSpecialOfferAsync();
            return Ok(categories);
        }

        // GET: api/categories/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSpecialOfferById(string id)
        {
            var category = await _specialOfferService.GetSpecialOfferByIdAsync(id);
            if (category == null)
                return NotFound("Kategori bulunamadı");

            return Ok(category);
        }

        // POST: api/categories
        [HttpPost]
        public async Task<IActionResult> CreateSpecialOffer(CreateSpecialOfferDto dto)
        {
            if (dto == null)
                return BadRequest("Dto alanı boş olamaz");

            await _specialOfferService.CreateSpecialOfferAsync(dto);
            return Ok("Özel Teklif başarıyla eklendi");
        }

        // DELETE: api/categories/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSpecialOffer(string id)
        {
            var category = await _specialOfferService.GetSpecialOfferByIdAsync(id);
            if (category == null)
                return NotFound("Özel Teklif bulunamadı");

            await _specialOfferService.DeleteSpecialOfferAsync(id);
            return Ok("Özel Teklif başarıyla silindi");
        }

        // PUT: api/categories/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSpecialOffer(string id, UpdateSpecialOfferDto dto)
        {
            if (dto == null)
                return BadRequest("Dto alanı boş olamaz");

            var category = await _specialOfferService.GetSpecialOfferByIdAsync(id);
            if (category == null)
                return NotFound("Özel Teklif bulunamadı");

            dto.SpecialOfferId = id;
            await _specialOfferService.UpdateSpecialOfferAsync(dto);
            return Ok("Özel Teklif başarıyla güncellendi");
        }
    }
}

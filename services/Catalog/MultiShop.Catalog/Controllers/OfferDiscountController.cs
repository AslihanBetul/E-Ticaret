using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MultiShop.Catalog.Dtos.OfferDiscountDtos;
using MultiShop.Catalog.Services.OfferDiscountServices;
using MultiShop.Catalog.Services.OfferDiscountServices;

namespace MultiShop.Catalog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OfferDiscountController : ControllerBase
    {

        private readonly IOfferDiscountService _offerDiscountService;

        public OfferDiscountController(IOfferDiscountService offerDiscountService)
        {
            _offerDiscountService = offerDiscountService;
        }


        [HttpGet]
        public async Task<IActionResult> OfferDiscountList()
        {
            var features = await _offerDiscountService.GetAllOfferDiscountsAsync();
            return Ok(features);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetOfferDiscountById(string id)
        {
            var OfferDiscount = await _offerDiscountService.GetOfferDiscountByIdAsync(id);
            if (OfferDiscount == null)
                return NotFound("İndirim Kampanyası bulunamadı");

            return Ok(OfferDiscount);
        }


        [HttpPost]
        public async Task<IActionResult> CreateOfferDiscount(CreateOfferDiscountDto dto)
        {
            if (dto == null)
                return BadRequest("Dto alanı boş olamaz");

            await _offerDiscountService.CreateOfferDiscountAsync(dto);
            return Ok("İndirim Kampanyası başarıyla eklendi");
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOfferDiscount(string id)
        {
            var OfferDiscount = await _offerDiscountService.GetOfferDiscountByIdAsync(id);
            if (OfferDiscount == null)
                return NotFound("İndirim Kampanyası  bulunamadı");

            await _offerDiscountService.DeleteOfferDiscountAsync(id);
            return Ok("İndirim Kampanyası  başarıyla silindi");
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOfferDiscount(string id, UpdateOfferDiscountDto dto)
        {
            if (dto == null)
                return BadRequest("Dto alanı boş olamaz");

            var OfferDiscount = await _offerDiscountService.GetOfferDiscountByIdAsync(id);
            if (OfferDiscount == null)
                return NotFound("İndirim Kampanyası  bulunamadı");

            dto.OfferDiscountId = id;
            await _offerDiscountService.UpdateOfferDiscountAsync(dto);
            return Ok("İndirim Kampanyası başarıyla güncellendi");
        }
    }
}

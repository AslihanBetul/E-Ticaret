using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MultiShop.Catalog.Dtos.AboutDtos;
using MultiShop.Catalog.Services.AboutServices;
using MultiShop.Catalog.Services.AboutServices;

namespace MultiShop.Catalog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AboutesController : ControllerBase
    {

        private readonly IAboutService _aboutService;

        public AboutesController(IAboutService aboutService)
        {
            _aboutService = aboutService;
        }

        [HttpGet]
        public async Task<IActionResult> AboutList()
        {
            var features = await _aboutService.GetAllAboutsAsync();
            return Ok(features);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetAboutById(string id)
        {
            var About = await _aboutService.GetAboutByIdAsync(id);
            if (About == null)
                return NotFound("Hakkımda içeriği bulunamadı");

            return Ok(About);
        }


        [HttpPost]
        public async Task<IActionResult> CreateAbout(CreateAboutDto dto)
        {
            if (dto == null)
                return BadRequest("Dto alanı boş olamaz");

            await _aboutService.CreateAboutAsync(dto);
            return Ok("Hakkımda içeriği başarıyla eklendi");
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAbout(string id)
        {
            var About = await _aboutService.GetAboutByIdAsync(id);
            if (About == null)
                return NotFound("Hakkımda içeriği  bulunamadı");

            await _aboutService.DeleteAboutAsync(id);
            return Ok("Hakkımda içeriği  başarıyla silindi");
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAbout(string id, UpdateAboutDto dto)
        {
            if (dto == null)
                return BadRequest("Dto alanı boş olamaz");

            var About = await _aboutService.GetAboutByIdAsync(id);
            if (About == null)
                return NotFound("Hakkımda içeriği  bulunamadı");

            dto.AboutId = id;
            await _aboutService.UpdateAboutAsync(dto);
            return Ok("Hakkımda içeriği güncellendi");
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiShop.Catalog.Dtos.CategoryDTO;
using MultiShop.Catalog.Services.CategoryServices;

namespace MultiShop.Catalog.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET: api/categories
        [HttpGet]
        public async Task<IActionResult> CategoryList()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return Ok(categories);
        }

        // GET: api/categories/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(string id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null)
                return NotFound("Kategori bulunamadı");

            return Ok(category);
        }

        // POST: api/categories
        [HttpPost]
        public async Task<IActionResult> CreateCategory( CreateCategoryDTO dto)
        {
            if (dto == null)
                return BadRequest("Dto alanı boş olamaz");

            await _categoryService.CreateCategoryAsync(dto);
            return Ok("Kategori başarıyla eklendi");
        }

        // DELETE: api/categories/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(string id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null)
                return NotFound("Kategori bulunamadı");

            await _categoryService.DeleteCategoryAsync(id);
            return Ok("Kategori başarıyla silindi");
        }

        // PUT: pi/categories/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(string id,  UpdateCategoryDTO dto)
        {
            if (dto == null)
                return BadRequest("Dto alanı boş olamaz");

            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null)
                return NotFound("Kategori bulunamadı");

            dto.CategoryID = id;
            await _categoryService.UpdateCategoryAsync(dto);
            return Ok("Kategori başarıyla güncellendi");
        }
    }
}
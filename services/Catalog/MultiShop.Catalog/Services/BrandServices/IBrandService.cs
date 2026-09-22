using MultiShop.Catalog.Dtos.BrandDtos;

namespace MultiShop.Catalog.Services.BrandServices
{
    public interface IBrandService
    {
        Task<List<ResultBrandDto>> GetAllBrandsAsync();
        Task CreateBrandAsync(CreateBrandDto createBrandDTO);
        Task UpdateBrandAsync(UpdateBrandDto updateBrandDTO);
        Task DeleteBrandAsync(string id);
        Task<GetByIdBrandDto> GetBrandByIdAsync(string id);
    }
}

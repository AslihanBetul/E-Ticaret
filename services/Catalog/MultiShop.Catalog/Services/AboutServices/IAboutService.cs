using MultiShop.Catalog.Dtos.AboutDtos;

namespace MultiShop.Catalog.Services.AboutServices
{
    public interface IAboutService
    {

        Task<List<ResultAboutDto>> GetAllAboutsAsync();
        Task CreateAboutAsync(CreateAboutDto createAboutDTO);
        Task UpdateAboutAsync(UpdateAboutDto updateAboutDTO);
        Task DeleteAboutAsync(string id);
        Task<GetByIdAboutDto> GetAboutByIdAsync(string id);
    }
}

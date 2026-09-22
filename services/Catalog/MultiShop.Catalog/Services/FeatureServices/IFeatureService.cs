
using MultiShop.Catalog.Dtos.FeatureDtos;

namespace MultiShop.Catalog.Services.FeatureServices
{
    public interface IFeatureService
    {

        Task<List<ResultFeatureDto>> GetAllFeaturesAsync();
        Task CreateFeatureAsync(CreateFeatureDto createFeatureDTO);
        Task UpdateFeatureAsync(UpdateFeatureDto updateFeatureDTO);
        Task DeleteFeatureAsync(string id);
        Task<GetByIdFeatureDto> GetFeatureByIdAsync(string id);
    }
}

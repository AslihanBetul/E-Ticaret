

using MultiShop.Catalog.Dtos.ProductImageDTO;

namespace MultiShop.Catalog.Services.ProductImageServices
{
    public interface IProductImageService
    {
        Task<List<ResultProductImgDTO>> GetAllProductImgAsync();
        Task CreateProductImgAsync(CreateProductImgDTO createProductImgDTO);
        Task UpdateProductImgAsync(UpdateProductImgDTO updateProductImgDTO);
        Task DeleteProductImgAsync(string id);
        Task<GetByIdProductImgDTO> GetProductImgByIdAsync(string id);
        Task<GetByIdProductImgDTO> GetByProductIdProductImageAsync(string id);
    }
}

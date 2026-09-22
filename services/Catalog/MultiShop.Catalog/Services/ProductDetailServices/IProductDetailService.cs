using MultiShop.Catalog.Dtos.ProductDetailDTO;


namespace MultiShop.Catalog.Services.ProductDetDetailServices
{
    public interface IProductDetailService
    {

        Task<List<ResultProductDetDTO>> GetAllProductDetAsync();
        Task CreateProductDetAsync(CreateProductDetDTO createProductDetDTO);
        Task UpdateProductDetAsync(UpdateProductDetDTO updateProductDetDTO);
        Task DeleteProductDetAsync(string id);
        Task<GetByIdProductDetDTO> GetProductDetByIdAsync(string id);
        Task<GetByIdProductDetDTO> GetByProductIdProductDetailAsync(string id);
    }
}

using AutoMapper;
using MongoDB.Driver;

using MultiShop.Catalog.Dtos.ProductDetailDTO;
using MultiShop.Catalog.Entities;
using MultiShop.Catalog.Services.ProductDetDetailServices;
using MultiShop.Catalog.Settings;

namespace MultiShop.Catalog.Services.ProductDetailServices
{
    public class ProductDetailService : IProductDetailService
    {
        private readonly IMongoCollection<ProductDetail> _productCollection;
        private readonly IMapper _mapper;

        public ProductDetailService(IMapper mapper, IDatabaseSettings _databaseSettings)
        {
            var client = new MongoClient(_databaseSettings.ConnectionString);
            var database = client.GetDatabase(_databaseSettings.DatabaseName);
            _productCollection = database.GetCollection<ProductDetail>(_databaseSettings.ProductDetailCollectionName);
            _mapper = mapper;
        }

        public async Task CreateProductDetAsync(CreateProductDetDTO createProductDetDTO)
        {
            var value = _mapper.Map<ProductDetail>(createProductDetDTO);
            await _productCollection.InsertOneAsync(value);
        }

        public async Task DeleteProductDetAsync(string id)
        {
            await _productCollection.DeleteOneAsync(x => x.ProductDetailID == id);
        }

        public async Task<List<ResultProductDetDTO>> GetAllProductDetAsync()
        {
          
            var values = await _productCollection.Find(productdet => true).ToListAsync();
            return _mapper.Map<List<ResultProductDetDTO>>(values);
        }

        public async Task<GetByIdProductDetDTO> GetProductDetByIdAsync(string id)
        {
            var values = await _productCollection.Find<ProductDetail>(x => x.ProductDetailID == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdProductDetDTO>(values);
        }

        public async Task UpdateProductDetAsync(UpdateProductDetDTO updateProductDetDTO)
        {
            var values = _mapper.Map<ProductDetail>(updateProductDetDTO);
            await _productCollection.FindOneAndReplaceAsync(x => x.ProductDetailID == updateProductDetDTO.ProductDetailID, values);
        }
    }
}

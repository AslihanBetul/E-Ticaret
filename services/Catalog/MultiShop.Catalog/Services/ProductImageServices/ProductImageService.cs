using AutoMapper;
using MongoDB.Driver;
using MultiShop.Catalog.Dtos.ProductDetailDTO;
using MultiShop.Catalog.Dtos.ProductImageDTO;
using MultiShop.Catalog.Entities;
using MultiShop.Catalog.Settings;

namespace MultiShop.Catalog.Services.ProductImageServices
{
    public class ProductImageService : IProductImageService
    {

        private readonly IMongoCollection<ProductImage> _productCollection;
        private readonly IMapper _mapper;

        public ProductImageService(IMapper mapper, IDatabaseSettings _databaseSettings)
        {
            var client = new MongoClient(_databaseSettings.ConnectionString);
            var database = client.GetDatabase(_databaseSettings.DatabaseName);
            _productCollection = database.GetCollection<ProductImage>(_databaseSettings.ProductImageCollectionName);
            _mapper = mapper;
        }

        public async Task CreateProductImgAsync(CreateProductImgDTO createProductImgDTO)
        {
            var value = _mapper.Map<ProductImage>(createProductImgDTO);
            await _productCollection.InsertOneAsync(value);
        }

        public async Task DeleteProductImgAsync(string id)
        {
            await _productCollection.DeleteOneAsync(x => x.ProductImageID == id);
        }

        public async Task<List<ResultProductImgDTO>> GetAllProductImgAsync()
        {
            var values = await _productCollection.Find(productımg=> true).ToListAsync();
            return _mapper.Map<List<ResultProductImgDTO>>(values);
        }

       
            public async Task <GetByIdProductImgDTO> GetByProductIdProductImageAsync(string productId)
        {
            var values = await _productCollection
                .Find(x => x.ProductID == productId)
                .FirstOrDefaultAsync();

            return _mapper.Map<GetByIdProductImgDTO>(values);
        }

        

        public async Task<GetByIdProductImgDTO> GetProductImgByIdAsync(string id)
        {
            var values = await _productCollection.Find<ProductImage>(x => x.ProductImageID == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdProductImgDTO>(values);
        }

        public async Task UpdateProductImgAsync(UpdateProductImgDTO dto)
        {
            var filter = Builders<ProductImage>.Filter.Eq(x => x.ProductID, dto.ProductID);

            var update = Builders<ProductImage>.Update
                .Set(x => x.Image1, dto.Image1)
                .Set(x => x.Image2, dto.Image2)
                .Set(x => x.Image3, dto.Image3);

            var result = await _productCollection.UpdateOneAsync(filter, update);

            if (result.MatchedCount == 0)
                throw new Exception("Bu ürüne ait görsel kaydı bulunamadı");
        }

    }
}

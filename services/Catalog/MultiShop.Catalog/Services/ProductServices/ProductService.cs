using AutoMapper;
using MongoDB.Driver;
using MultiShop.Catalog.Dtos.CategoryDTO;
using MultiShop.Catalog.Dtos.ProductDTO;
using MultiShop.Catalog.Entities;
using MultiShop.Catalog.Settings;

namespace MultiShop.Catalog.Services.ProductServices
{
    public class ProductService : IProductService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<Product> _productColletion;
        private readonly IMongoCollection<Category> _categoryColletion;

        public  ProductService(IMapper mapper,IDatabaseSettings _databaseSettings )
        { 
            var client = new MongoClient(_databaseSettings.ConnectionString);
            var database = client.GetDatabase(_databaseSettings.DatabaseName);
            _productColletion = database.GetCollection<Product>(_databaseSettings.ProductCollectionName);
            _categoryColletion = database.GetCollection<Category>(_databaseSettings.CategoryCollectionName);
            _mapper = mapper;
        }

       
        public async Task CreateProductAsync(CreateProductDTO createProductDTO)
        {
            var values = _mapper.Map<Product>(createProductDTO);
            await _productColletion.InsertOneAsync(values);
        }

        public async Task DeleteProductAsync(string id)
        {
         await _productColletion.DeleteOneAsync(x => x.ProductID == id);
        }

        public async Task<List<ResultProductDTO>> GetAllProductAsync()
        {
           var values = await _productColletion.Find(product => true).ToListAsync();
            return _mapper.Map<List<ResultProductDTO>>(values);
        }

        public async Task<GetByIdProductDTO> GetProductByIdAsync(string id)
        {
         var values = await  _productColletion.Find<Product>(x => x.ProductID == id).FirstOrDefaultAsync();
            
            return _mapper.Map<GetByIdProductDTO>(values);
        }

        public async Task UpdateProductAsync(UpdateProductDTO updateProductDTO)
        {
           var values = _mapper.Map<Product>(updateProductDTO);
              await _productColletion.ReplaceOneAsync(x => x.ProductID == updateProductDTO.ProductID, values);
        }

        public async Task<List<ResultProductsWithCategoryDto>> GetProductsWithCategoryAsync()
        {
            var values = await _productColletion.Find(x => true).ToListAsync();

            foreach (var item in values)
            {
                var category = await _categoryColletion
                    .Find(x => x.CategoryID == item.CategoryID)
                    .FirstOrDefaultAsync();

                if (category == null)
                {
                    Console.WriteLine($"Kategori bulunamadı: {item.CategoryID}");
                }

                item.Category = category;
            }

            return _mapper.Map<List<ResultProductsWithCategoryDto>>(values);
        }

        public async Task<List<ResultProductsWithCategoryDto>> GetProductsWithCategoryByCategoryIdAsync(string categoryId)
        {
            var values = await _productColletion
                .Find(x => x.CategoryID == categoryId)
                .ToListAsync();

            foreach (var item in values)
            {
                item.Category = await _categoryColletion
                    .Find(x => x.CategoryID == item.CategoryID)
                    .FirstOrDefaultAsync();
            }

            return _mapper.Map<List<ResultProductsWithCategoryDto>>(values);
        }

    }
}

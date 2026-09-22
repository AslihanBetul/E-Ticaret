using MultiShop.Catalog.Dtos.CategoryDTO;

namespace MultiShop.Catalog.Dtos.ProductDTO
{
    public class ResultProductsWithCategoryDto
    {
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public string ProductImageUrl { get; set; }
        public string ProductDesc { get; set; }
        public string CategoryID { get; set; }
        public ResultCategoryDTO  Category{ get; set; }
    }
}

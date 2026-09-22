namespace MultiShop.Catalog.Dtos.CategoryDTO
{
    public class CreateCategoryDTO
    {

        //ID otomatik olarak MongoDB tarafından oluşturulacak
        public String CategoryName { get; set; }
        public String ImageUrl { get; set; }
    }
}

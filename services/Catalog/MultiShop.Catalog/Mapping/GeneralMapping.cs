using AutoMapper;
using MultiShop.Catalog.Dtos.CategoryDTO;
using MultiShop.Catalog.Dtos.ProductDetailDTO;
using MultiShop.Catalog.Dtos.ProductDTO;
using MultiShop.Catalog.Dtos.ProductImageDTO;
using MultiShop.Catalog.Entities;

namespace MultiShop.Catalog.Mapping
{
    public class GeneralMapping : Profile
    {
      public GeneralMapping()
        {
       // Entity propertyleri ile dto propertylerini eşleme yapar
       CreateMap<Category,ResultCategoryDTO>().ReverseMap();
       CreateMap<Category,CreateCategoryDTO>().ReverseMap();
       CreateMap<Category,UpdateCategoryDTO>().ReverseMap();
       CreateMap<Category,GetByIdCategoryDTO>().ReverseMap();


       CreateMap<Product, ResultProductDTO>().ReverseMap();
       CreateMap<Product, CreateProductDTO>().ReverseMap();
       CreateMap<Product, UpdateProductDTO>().ReverseMap();
       CreateMap<Product, GetByIdProductDTO>().ReverseMap();


      
       CreateMap<ProductDetail, ResultProductDetDTO>().ReverseMap();
       CreateMap<ProductDetail, CreateProductDetDTO>().ReverseMap();
       CreateMap<ProductDetail, UpdateProductDetDTO>().ReverseMap();
       CreateMap<ProductDetail, GetByIdProductDetDTO>().ReverseMap();

             


       CreateMap<ProductImage, ResultProductImgDTO>().ReverseMap();
       CreateMap<ProductImage, CreateProductImgDTO>().ReverseMap();
       CreateMap<ProductImage, UpdateProductImgDTO>().ReverseMap();
       CreateMap<ProductImage, GetByIdProductImgDTO>().ReverseMap();

        }

      
    }
}

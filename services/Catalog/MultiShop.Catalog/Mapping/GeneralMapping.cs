using AutoMapper;
using MultiShop.Catalog.Dtos.AboutDtos;
using MultiShop.Catalog.Dtos.BrandDtos;
using MultiShop.Catalog.Dtos.CategoryDTO;
using MultiShop.Catalog.Dtos.FeatureDtos;
using MultiShop.Catalog.Dtos.FeatureSliderDTO;
using MultiShop.Catalog.Dtos.OfferDiscountDtos;
using MultiShop.Catalog.Dtos.ProductDetailDTO;
using MultiShop.Catalog.Dtos.ProductDTO;
using MultiShop.Catalog.Dtos.ProductImageDTO;
using MultiShop.Catalog.Dtos.SpecialOfferDtos;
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
       CreateMap<Product, ResultProductsWithCategoryDto>().ReverseMap();



       CreateMap<ProductDetail, ResultProductDetDTO>().ReverseMap();
       CreateMap<ProductDetail, CreateProductDetDTO>().ReverseMap();
       CreateMap<ProductDetail, UpdateProductDetDTO>().ReverseMap();
       CreateMap<ProductDetail, GetByIdProductDetDTO>().ReverseMap();

             


       CreateMap<ProductImage, ResultProductImgDTO>().ReverseMap();
       CreateMap<ProductImage, CreateProductImgDTO>().ReverseMap();
       CreateMap<ProductImage, UpdateProductImgDTO>().ReverseMap();
       CreateMap<ProductImage, GetByIdProductImgDTO>().ReverseMap();


       CreateMap<FeatureSlider, ResultFeatureSliderDto>().ReverseMap();
       CreateMap<FeatureSlider, CreateFeatureSliderDto>().ReverseMap();
       CreateMap<FeatureSlider, UpdateFeatureSliderDto>().ReverseMap();
       CreateMap<FeatureSlider, GetByIdFeatureSliderDTO>().ReverseMap();


       CreateMap<SpecialOffer, ResultSpecialOfferDto>().ReverseMap();
       CreateMap<SpecialOffer, CreateSpecialOfferDto>().ReverseMap();
       CreateMap<SpecialOffer, UpdateSpecialOfferDto>().ReverseMap();
       CreateMap<SpecialOffer, GetByIdSpecialOfferDto>().ReverseMap();


       CreateMap<Feature, ResultFeatureDto>().ReverseMap();
       CreateMap<Feature, CreateFeatureDto>().ReverseMap();
       CreateMap<Feature, UpdateFeatureDto>().ReverseMap();
       CreateMap<Feature, GetByIdFeatureDto>().ReverseMap();


       CreateMap<OfferDiscount, ResultOfferDiscountDto>().ReverseMap();
       CreateMap<OfferDiscount, CreateOfferDiscountDto>().ReverseMap();
       CreateMap<OfferDiscount, UpdateOfferDiscountDto>().ReverseMap();
       CreateMap<OfferDiscount, GetByIdOfferDiscountDto>().ReverseMap();


       CreateMap<Brand, ResultBrandDto>().ReverseMap();
       CreateMap<Brand, CreateBrandDto>().ReverseMap();
       CreateMap<Brand, UpdateBrandDto>().ReverseMap();
       CreateMap<Brand, GetByIdBrandDto>().ReverseMap();




       CreateMap<About, ResultAboutDto>().ReverseMap();
       CreateMap<About, CreateAboutDto>().ReverseMap();
       CreateMap<About, UpdateAboutDto>().ReverseMap();
       CreateMap<About, GetByIdAboutDto>().ReverseMap();

        }


    }
}

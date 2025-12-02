using MultiShop.Discount.Dtos;

namespace MultiShop.Discount.Services
{
    public interface IDiscountService
    {

       public Task<List<ResultDiscountCouponDTO>> GetAllDiscountCouponAsync();
        public Task CreateDiscountCouponAsync(CreateDiscountCouponDTO createCouponDto);

        public Task UpdateDiscountCouponAsync(UpdateDiscountCouponDTO updateCouponDto);

      public  Task DeleteDiscountCouponAsync(int id);

       public Task<GetByIdDiscountCouponDTO> GetByIdDiscountCouponAsync(int id);
    }
}

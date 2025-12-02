using System.ComponentModel.DataAnnotations;

namespace MultiShop.Discount.Dtos
{
    public class UpdateDiscountCouponDTO
    {
        public int CouponId { get; set; }
        [Required]

        public string Code { get; set; }
        public int Rate { get; set; }
        public bool IsActive { get; set; }
        public DateTime ValidDate { get; set; }
    }
}

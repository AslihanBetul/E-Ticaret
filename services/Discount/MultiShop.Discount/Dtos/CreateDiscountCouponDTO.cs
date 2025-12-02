using System.ComponentModel.DataAnnotations;

namespace MultiShop.Discount.Dtos
{
    public class CreateDiscountCouponDTO
    {
        [Required]
        public   string  Code { get; set; } // required keyword to enforce non-null assignment bu .net 8 den sonra gelmiş
        public int Rate { get; set; }
        public bool IsActive { get; set; }
        public DateTime ValidDate { get; set; }
    }
}

namespace MultiShop.Discount.Dtos
{
    public class GetByIdDiscountCouponDTO
    {
        public int CouponId { get; set; }
        public string Code { get; set; } = string.Empty; // null olmasın
        public int Rate { get; set; }
        public bool IsActive { get; set; }
        public DateTime ValidDate { get; set; }
    }
}

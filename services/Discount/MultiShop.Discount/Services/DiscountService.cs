using Dapper;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using MultiShop.Discount.Context;
using MultiShop.Discount.Dtos;
using MultiShop.Discount.Services;

namespace MultiShop.Discount.Services
{
    public class DiscountService : IDiscountService
    {

        private readonly DapperContext _context;
        public DiscountService(DapperContext context)
        {
            _context = context;
        }

        public async Task CreateDiscountCouponAsync(CreateDiscountCouponDTO createCouponDto)
        {
            string sql = "INSERT INTO Coupons (Code, Rate, IsActive, ValidDate) VALUES (@code, @rate, @isActive, @validDate)";


            var parameters = new DynamicParameters();
            parameters.Add("@code", createCouponDto.Code);
            parameters.Add("@rate", createCouponDto.Rate);
            parameters.Add("@isActive", createCouponDto.IsActive);
            parameters.Add("@validDate", createCouponDto.ValidDate);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(sql, parameters);
            }
        }


        public async Task DeleteDiscountCouponAsync(int id)
        {
            string sql = "DELETE FROM Coupons WHERE CouponId = @couponId";
            var parameters = new DynamicParameters();
            parameters.Add("@couponId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(sql, parameters);
            }
        }

        public async Task<List<ResultDiscountCouponDTO>> GetAllDiscountCouponAsync()
        {
            string sql = "SELECT * FROM Coupons";
            using (var connection = _context.CreateConnection())
            {
                var coupons = await connection.QueryAsync<ResultDiscountCouponDTO>(sql);
                return coupons.ToList();
            }
        }

        public async Task<GetByIdDiscountCouponDTO> GetByIdDiscountCouponAsync(int id)
        {
            string sql = "SELECT * FROM Coupons WHERE CouponId = @couponId";
            var parameters = new DynamicParameters();
            parameters.Add("@couponId", id);
            using (var connection = _context.CreateConnection())
            {
                var coupon = await connection.QueryFirstOrDefaultAsync<GetByIdDiscountCouponDTO>(sql, parameters);
                return coupon;
            }
        }

        public async Task UpdateDiscountCouponAsync(UpdateDiscountCouponDTO updateCouponDto)
        {
            string sql = @"UPDATE Coupons 
                   SET Code = @code, Rate = @rate, IsActive = @isActive, ValidDate = @validDate
                   WHERE CouponId = @couponId";

            var parameters = new DynamicParameters();
            parameters.Add("@couponId", updateCouponDto.CouponId);
            parameters.Add("@code", updateCouponDto.Code);
            parameters.Add("@rate", updateCouponDto.Rate);
            parameters.Add("@isActive", updateCouponDto.IsActive);
            parameters.Add("@validDate", updateCouponDto.ValidDate);

            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(sql, parameters);
        }
    }
}

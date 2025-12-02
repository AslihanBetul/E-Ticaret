using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MultiShop.Basket.Dtos;
using MultiShop.Basket.LoginServices;
using MultiShop.Basket.Services;

namespace MultiShop.Basket.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class BasketsController : ControllerBase
    {
        private readonly IBasketService _basketService;
        private readonly ILoginService _loginService;

        public BasketsController(ILoginService loginService, IBasketService basketService)
        {
            _loginService = loginService;
            _basketService = basketService;
        }


        [HttpGet]
        public async Task<IActionResult> GetMyBasketDetail()
        {
            var userId = _loginService.GetUserId;
            if (string.IsNullOrWhiteSpace(userId))
            {
                userId = "633fb103-0753-4b6b-9fcb-3ea53cca31e8"; // TEST AMAÇLI
            }

            var values = await _basketService.GetBasket(userId);
            return Ok(values);
        }


        [HttpPost]
        public async Task<IActionResult> SaveMyBasket(BasketTotalDto basketTotalDto)
        {
            // Manuel userId atıyoruz, token okumaya gerek kalmıyor
            basketTotalDto.UserId = _loginService.GetUserId ?? "633fb103-0753-4b6b-9fcb-3ea53cca31e8";

            await _basketService.SaveBasket(basketTotalDto);
            return Ok("Sepetteki değişiklikler başarıyla kaydedildi");
        }



        [HttpDelete]
        public async Task<IActionResult> DeleteBasket()
        {
          await _basketService.DeleteBasket(_loginService.GetUserId);
            return Ok("Sepetteki başarıyla silindi");
        }





    }
}

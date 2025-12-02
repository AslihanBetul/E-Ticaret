using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace MultiShop.Basket.LoginServices
{
    public class LoginService : ILoginService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LoginService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetUserId
        {
            get
            {
                var user = _httpContextAccessor.HttpContext?.User;

                // Token hiç gelmezse
                if (user == null || !user.Identity.IsAuthenticated)
                    return null;

                // "sub" claim’ini al
                var userId = user.FindFirst("sub")?.Value;

                return userId ?? null;
            }
        }
    }
}

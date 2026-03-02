using SocialMedia.Buisness.Dtos.TokenDto;
using SocialMedia.Buisness.Dtos;
using System.Net.Http.Headers;
using System.Text;

namespace SocialMedia.Mvc.Handlers
{
    public class AuthTokenHandler : DelegatingHandler
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string CookieName = "AccessToken";
        private const string RefreshTokenCookieName = "RefreshToken";

        public AuthTokenHandler(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var ctx = _httpContextAccessor.HttpContext;

            var tokenValue = ctx?.Request?.Cookies[CookieName];

            if (!string.IsNullOrWhiteSpace(tokenValue))
            {
                var raw = tokenValue.StartsWith("Bearer ", System.StringComparison.OrdinalIgnoreCase)
                    ? tokenValue.Substring("Bearer ".Length)
                    : tokenValue;

                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", raw);
            }

            var response = await base.SendAsync(request, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                if(response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    ctx!.Response.Redirect("/Account/Login");

                }
                
                if(response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    ctx!.Response.Redirect("/Home/AccessDenied");

                }

            }

            return response;

        }
    }
}

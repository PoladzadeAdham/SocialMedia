using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialMedia.Buisness.Dtos;
using SocialMedia.Buisness.Dtos.TokenDto;
using SocialMedia.Buisness.Dtos.UserDto;
using System.Text;
using System.Text.Json;

namespace SocialMedia.Mvc.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _httpClient;

        public AccountController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("ApiClient"); // ⭐ çox vacib
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("AccessToken");
            return RedirectToAction("Login");
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var response = await _httpClient.PostAsJsonAsync("api/Auth/Register", dto);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                ModelState.AddModelError(string.Empty, string.IsNullOrWhiteSpace(error) ? response.ReasonPhrase! : error);
                return View(dto);

            }

            return RedirectToAction("Login");

        }

        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var response = await _httpClient.PostAsJsonAsync("api/Auth", dto);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                ModelState.AddModelError(string.Empty, string.IsNullOrWhiteSpace(error) ? response.ReasonPhrase! : error);
                return View(dto);

            }

            var tokenResult = await response.Content.ReadFromJsonAsync<ResultDto<AccessTokenDto>>();

            if (tokenResult is null)
            {
                ModelState.AddModelError(string.Empty, "Invalid response from authentication server");
                return View(dto);
            }

            Response.Cookies.Append("AccessToken", tokenResult.Data!.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                Expires = tokenResult.Data.ExpirationDate.AddMinutes(60)
            });


            return RedirectToAction("Index", "Profile");
        }


    }
}

using CloudinaryDotNet;
using Microsoft.AspNetCore.Mvc;
using SocialMedia.Buisness.Dtos;
using SocialMedia.Buisness.Dtos.UserProfileDto;
using SocialMedia.Mvc.Model;
using System.Threading.Tasks;

namespace SocialMedia.Mvc.Controllers
{
    
    public class ProfileController : Controller
    {
        private readonly HttpClient _httpClient;

        public ProfileController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("ApiClient");
        }

        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("api/UserProfile/header");

            if (!response.IsSuccessStatusCode)
            {
                return Json(response);
            }

            var result = await response.Content.ReadFromJsonAsync<ResultDto<ProfileHeaderDto>>();

            var data = result.Data;

            ViewBag.ProfileHeader = data;

            return View(data);
        }


        public async Task<IActionResult> AccountSetting()
        {
            var response = await _httpClient.GetAsync("api/UserProfile/account-settings");

            if (!response.IsSuccessStatusCode)
            {
                return Json(response);
            }

            var result = await response.Content.ReadFromJsonAsync<ResultDto<UpdateAccountSettingsDto>>();

            var data = result?.Data;

            var response2 = await _httpClient.GetAsync("api/UserProfile/social-links");

            if (!response2.IsSuccessStatusCode)
            {
                return Json(response2);
            }

            var result2 = await response2.Content.ReadFromJsonAsync<ResultDto<UpdateSocialMediaDto>>();

            var data2 = result2?.Data;

            var vm = new AccountSettingPageVm
            {
                AccountSettings = data,
                SocialMedia = data2
            };

            return View(vm);
        }


        [HttpPost]
        public async Task<IActionResult> AccountSetting(AccountSettingPageVm model)
        {
            ModelState.Clear();

            if (model.AccountSettings == null)
                return RedirectToAction("AccountSetting");

            // PUT request göndəririk
            var response = await _httpClient.PutAsJsonAsync("api/UserProfile/account-settings", model.AccountSettings);

            if (!response.IsSuccessStatusCode)
            {
                // Xəta baş verərsə
                var errorContent = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", errorContent);
                return View(model);
            }

            // Update uğurlu oldu
            TempData["Success"] = "Hesab parametrləri uğurla yeniləndi!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> SocialMedia(AccountSettingPageVm model)
        {
            ModelState.Clear();

            if (model.SocialMedia == null)
                return RedirectToAction("AccountSetting");

            var response = await _httpClient.PutAsJsonAsync("api/UserProfile/social-links", model.SocialMedia);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", errorContent);
                return RedirectToAction("AccountSetting");
            }

            TempData["Success"] = "Hesab parametrləri uğurla yeniləndi!";
            return RedirectToAction("Index");

        }

        

    }
}

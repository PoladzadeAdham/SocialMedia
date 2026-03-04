using Microsoft.AspNetCore.Mvc;
using SocialMedia.Buisness.Dtos;
using SocialMedia.Buisness.Dtos.PostDto;
using SocialMedia.Buisness.Dtos.UserProfileDto;
using SocialMedia.Core.Entities;
using SocialMedia.Mvc.Model;

namespace SocialMedia.Mvc.Controllers
{

    public class ProfileController : Controller
    {
        private readonly HttpClient _httpClient;

        public ProfileController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("ApiClient");
        }

        [HttpPost]
        public async Task<IActionResult> ToggleLike(Guid postId)
        {
            var response = await _httpClient.PostAsync(
        $"api/PostLike/{postId}",
        null); // body lazım deyil

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return Content(error);
            }

            return RedirectToAction("Index");

        }


        public async Task<IActionResult> EditProfile()
        {
            var response = await _httpClient.GetAsync("api/UserProfile");

            if (!response.IsSuccessStatusCode)
            {
                return Json(response);
            }

            var result = await response.Content.ReadFromJsonAsync<ResultDto<UserProfileDto>>();

            var data = result.Data;

            UpdateUserProfileDto dto = new()
            {
                FirstName = data.FirstName,
                LastName = data.LastName,
                City = data.City,
                State = data.State,
                Country = data.Country,
                Gender = data.Gender,
                DateOfBirth = data.DateOfBirth,
                MaritalStatus = data.MaritalStatus,
                Address = data.Address,
            };

            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> EditProfile(UpdateUserProfileDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            using var content = new MultipartFormDataContent();

            // String sahələr
            content.Add(new StringContent(dto.FirstName ?? ""), "FirstName");
            content.Add(new StringContent(dto.LastName ?? ""), "LastName");
            content.Add(new StringContent(dto.City ?? ""), "City");
            content.Add(new StringContent(dto.State ?? ""), "State");
            content.Add(new StringContent(dto.Country ?? ""), "Country");
            content.Add(new StringContent(dto.Gender ?? ""), "Gender");
            content.Add(new StringContent(dto.MaritalStatus ?? ""), "MaritalStatus");
            content.Add(new StringContent(dto.Address ?? ""), "Address");

            if (dto.DateOfBirth.HasValue)
            {
                content.Add(new StringContent(dto.DateOfBirth.Value.ToString("yyyy-MM-dd")),
                            "DateOfBirth");
            }

            // Profile Image
            if (dto.ProfileImage != null)
            {
                var streamContent = new StreamContent(dto.ProfileImage.OpenReadStream());
                streamContent.Headers.ContentType =
                    new System.Net.Http.Headers.MediaTypeHeaderValue(dto.ProfileImage.ContentType);

                content.Add(streamContent, "ProfileImage", dto.ProfileImage.FileName);
            }

            // Cover Image
            if (dto.CoverImage != null)
            {
                var streamContent = new StreamContent(dto.CoverImage.OpenReadStream());
                streamContent.Headers.ContentType =
                    new System.Net.Http.Headers.MediaTypeHeaderValue(dto.CoverImage.ContentType);

                content.Add(streamContent, "CoverImage", dto.CoverImage.FileName);
            }

            var response = await _httpClient.PutAsync("api/UserProfile", content);

            if (!response.IsSuccessStatusCode)
            {
                // Xəta baş verərsə
                var errorContent = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", errorContent);
                return View(dto);
            }

            return RedirectToAction("Index");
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

            var response2 = await _httpClient.GetAsync("api/Post/my-posts");

            if (!response2.IsSuccessStatusCode)
            {
                return View(data);
            }

            var result2 = await response2.Content.ReadFromJsonAsync<ResultDto<IEnumerable<GetPostDto>>>();

            var data2 = result2.Data;

            ViewBag.MyPosts = data2;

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

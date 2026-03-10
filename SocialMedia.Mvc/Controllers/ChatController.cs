using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocialMedia.Buisness.Dtos;
using SocialMedia.Buisness.Dtos.ChatViewModels;
using SocialMedia.Buisness.Dtos.UserProfileDto;
using SocialMedia.Core.Entities;
using SocialMedia.DataAccess.Context;
using System.Threading.Tasks;

namespace SocialMedia.Mvc.Controllers
{
    public class ChatController : Controller
    {
        private readonly HttpClient _httpClient;

        public ChatController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("ApiClient"); // ⭐ çox vacib
        }

        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("api/Chat");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Chatlar gətirilə bilmədi";
                return View(new List<ChatGetVM>());
            }

            var chats = await response.Content.ReadFromJsonAsync<List<ChatGetVM>>();

            return View(chats);
        }


        [HttpPost]
        public async Task<IActionResult> SendMessage(MessageCreateVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var response = await _httpClient.PostAsJsonAsync(
                    "api/Chat", vm);

            if (!response.IsSuccessStatusCode)
            {
                return BadRequest();
            }


            var result = await response.Content.ReadFromJsonAsync<MessageGetVM>();


            return PartialView("_messageDetailPartial", result);

        }

    }
}

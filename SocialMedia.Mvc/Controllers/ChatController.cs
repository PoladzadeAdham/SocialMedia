using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocialMedia.Buisness.Dtos;
using SocialMedia.Buisness.Dtos.ChatViewModels;
using SocialMedia.Buisness.Dtos.UserProfileDto;
using SocialMedia.Core.Entities;
using SocialMedia.DataAccess.Context;
using SocialMedia.Mvc.Model;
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

        [HttpGet]
        public async Task<IActionResult> SearchUsers(string username)
        {
            var response = await _httpClient.GetAsync($"api/Chat/search-users?username={username}");

            if (!response.IsSuccessStatusCode)
                return Json(new List<object>());

            var users = await response.Content.ReadFromJsonAsync<List<object>>();

            return Json(users);
        }


        public async Task<IActionResult> Index(Guid? id)
        {
            var response = await _httpClient.GetAsync("api/Chat");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Chatlar gətirilə bilmədi";
                return View(new ChatIndexVM { Chats = new List<ChatGetVM>(), SelectedChat = null });
            }

            var chats = await response.Content.ReadFromJsonAsync<List<ChatGetVM>>();

            var selectedChat = chats?.FirstOrDefault(x => x.Id == id) ?? chats?.FirstOrDefault();

            return View(new ChatIndexVM
            {
                Chats = chats,
                SelectedChat = selectedChat
            });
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


        [HttpGet]
        public async Task<IActionResult> CreateChat(string userId)
        {
            // POST request API-yə
            var response = await _httpClient.PostAsync($"api/Chat/create?userId={userId}", null);
            if (!response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            // JSON-dan Guid oxu
            var chatId = await response.Content.ReadFromJsonAsync<Guid>();

            return RedirectToAction("Index", new { id = chatId });
        }

    }
}

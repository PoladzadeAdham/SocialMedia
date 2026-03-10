using Microsoft.AspNetCore.Mvc;
using SocialMedia.Buisness.Dtos.CommentDto;
using SocialMedia.Buisness.Dtos.PostDto;

namespace SocialMedia.Mvc.Controllers
{
    public class PostController : Controller
    {
        private readonly HttpClient _httpClient;

        public PostController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("ApiClient"); // ⭐ çox vacib
        }

        [HttpPost]
        public async Task<IActionResult> AddComment(CreateCommentDto dto, string username = "")
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Index", "Profile", new { username = username });
            }

            var response = await _httpClient.PostAsJsonAsync("api/Comment", dto);

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Comment əlavə olunmadı";
                return RedirectToAction("Index", "Profile", new { username = username });
            }

            // Burada redirect edirik - HƏMİ profile page-də qalır
            return RedirectToAction("Index", "Profile", new { username = username });

        }


        [HttpPost]
        public async Task<IActionResult> DeletePost(Guid id)
        {
            var response = await _httpClient.DeleteAsync($"api/Post/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Post silinmədi";
                return RedirectToAction("Index");
            }

            return RedirectToAction("Index", "Profile");
        }


        [HttpGet]
        public IActionResult CreatePost()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePost(CreatePostDto dto)
        {
            using var content = new MultipartFormDataContent();

            if (!string.IsNullOrEmpty(dto.Content))
                content.Add(new StringContent(dto.Content), "Content");

            if (dto.Image != null)
            {
                var streamContent = new StreamContent(dto.Image.OpenReadStream());
                streamContent.Headers.ContentType =
                    new System.Net.Http.Headers.MediaTypeHeaderValue(dto.Image.ContentType);
                content.Add(streamContent, "Image", dto.Image.FileName);
            }

            var response = await _httpClient.PostAsync("api/Post", content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                TempData["Error"] = error;
                return RedirectToAction("CreatePost");
            }

            return RedirectToAction("Index", "Profile");
        }

    }
}

using Microsoft.AspNetCore.Mvc;

namespace SocialMedia.Mvc.Controllers
{
    public class TodoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

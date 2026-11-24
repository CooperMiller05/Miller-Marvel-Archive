using Microsoft.AspNetCore.Mvc;

namespace MarvelArchive.Controllers
{
    public class MapController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

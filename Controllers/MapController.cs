using MarvelArchive.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MarvelArchive.Controllers
{
    public class MapController : Controller
    {
        private readonly MarvelDbContext _context;

        public MapController(MarvelDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View();
        }

        public async Task<IActionResult> GetLocations()
        {
            var locations = await _context.MapLocations
                .Where(l => l.IsVisible)
                .Select(l => new
                {
                    l.Id,
                    l.Name,
                    l.Description,
                    l.City,
                    l.Latitude,
                    l.Longitude,

                    Characters = l.CharacterLocations
                        .Where(cl => cl.Character.IsVisible)
                        .Select(cl => new
                        {
                            cl.Character.Id,
                            cl.Character.HeroName,
                            cl.RelationshipType
                        })
                        .ToList()
                })
                .ToListAsync();

            return Json(locations);
        }
    }
}
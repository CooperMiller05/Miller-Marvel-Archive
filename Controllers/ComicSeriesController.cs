using MarvelArchive.Data;
using MarvelArchive.Models;
using MarvelArchive.Services;
using MarvelArchive.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MarvelArchive.Controllers
{
    public class ComicSeriesController : Controller
    {
        private readonly ComicApiService _apiService;
        private readonly MarvelDbContext _context;

        public ComicSeriesController(MarvelDbContext context, ComicApiService apiService)
        {
            _context = context;
            _apiService = apiService;
        }

        public async Task<IActionResult> Index(string? search, string sort = "atoz", int page = 1)
        {
            const int pageSize = 25;

            var allComics = await _context.ComicSeries.AsNoTracking().Select(c => new ComicSeries
            {
                Id = c.Id,
                Title = c.Title,
                IsVisible = c.IsVisible
            }).ToListAsync();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                allComics = allComics.Where(c => c.Title?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false).ToList();
            }

            if (sort == "ztoa")
            {
                allComics = allComics.OrderByDescending(c => c.Title).ToList();
            }
            else
            {
                allComics = allComics.OrderBy(c => c.Title).ToList();
            }

            int totalComics = allComics.Count;

            int totalPages = (int)Math.Ceiling(totalComics / (double)pageSize);

            page = Math.Max(1, page);
            page = totalPages > 0 ? Math.Min(page, totalPages) : 1;

            var comics = allComics.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.Search = search;
            ViewBag.Sort = sort;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(comics);
        }

        public async Task<IActionResult> Details(int id)
        {
            var comicSeries = await _context.ComicSeries.Include(s => s.ComicIssues).FirstOrDefaultAsync(s => s.Id == id);

            if (comicSeries == null)
                return NotFound();

            if (!User.IsInRole("Admin") && !comicSeries.IsVisible)
                return NotFound();

            if (!User.IsInRole("Admin"))
            {
                comicSeries.ComicIssues = comicSeries.ComicIssues
                    .Where(i => i.IsVisible)
                    .OrderBy(i => i.IssueNumber)
                    .ToList();
            }

            return View(comicSeries);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ImportComicSeries()
        {
            int offset = 0;
            int limit = 100;
            bool hasNext;

            do
            {
                var page = await _apiService.GetComicSeriesPageAsync(offset, limit);

                foreach (var series in page.Items)
                {
                    var exists = await _context.ComicSeries.AnyAsync(s => s.SeriesId == series.SeriesId);

                    if (exists == false)
                    {
                        _context.ComicSeries.Add(series);
                    }
                }

                await _context.SaveChangesAsync();

                offset += limit;
                hasNext = page.HasNext;

            } while (hasNext);

            return Ok("Comic series import complete!");
        }
    }
}
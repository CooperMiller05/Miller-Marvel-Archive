
using MarvelArchive.Data;
using MarvelArchive.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MarvelArchive.Controllers
{
    public class ComicIssueController : Controller
    {
        private readonly ComicApiService _apiService;
        private readonly MarvelDbContext _context;

        public ComicIssueController(MarvelDbContext context, ComicApiService apiService)
        {
            _apiService = apiService;
            _context = context;
        }

        public async Task<IActionResult> Details(int id)
        {
            var comicIssue = await _context.ComicIssues.Include(i => i.ComicSeries).FirstOrDefaultAsync(i => i.Id == id);

            if (comicIssue == null)
            {
                return NotFound();
            }

            if (!User.IsInRole("Admin") && !comicIssue.IsVisible)
            {
                return NotFound();
            }

            return View(comicIssue);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ImportAllComicIssues()
        {
            int offset = 0;
            int limit = 100;
            bool hasNext;

            do
            {
                var page = await _apiService.GetComicIssuesPageAsync(offset, limit);

                foreach (var issue in page.Items)
                {
                    var exists = await _context.ComicIssues.AnyAsync(i => i.IssueId == issue.IssueId);

                    if (exists == false)
                    {
                        _context.ComicIssues.Add(issue);
                    }
                }

                await _context.SaveChangesAsync();

                offset += limit;
                hasNext = page.HasNext;

            } while (hasNext);

            return Ok("Comic issue import complete!");
        }
    }
}
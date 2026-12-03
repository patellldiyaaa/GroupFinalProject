using GroupFinalProject.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using GroupFinalProject.Data;
using Microsoft.EntityFrameworkCore;

namespace GroupFinalProject.Controllers
{

    public class HomeController : Controller
    {
        private readonly MovieDbContext _context;

        public HomeController(MovieDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var featuredMovies = await _context.Movies
    .Include(movie => movie.Genre)
    .Include(movie => movie.Director)
    .Where(movie => movie.IsFeatured)
    .OrderBy(movie => movie.Title)
    .Take(6)
    .AsNoTracking()
    .ToListAsync();

            return View(featuredMovies);
        }

        public IActionResult AboutUs()
        {
            return View();
        }

        public IActionResult Genres()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

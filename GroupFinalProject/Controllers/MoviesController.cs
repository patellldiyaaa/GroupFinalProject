using GroupFinalProject.Data;
using GroupFinalProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GroupFinalProject.Controllers
{
    public class MoviesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Favorites()
        {
            return View();
        }


        private readonly MovieDbContext _context;

        public MoviesController(MovieDbContext context)
        {
            _context = context;
        }

        [HttpGet("/Library")]
        public async Task<IActionResult> Library()
        {
            var movies = await _context.Movies
                .Include(movie => movie.Genre)
                .OrderBy(movie => movie.Title)
                .ToListAsync();

            return View(movies);
        }


    }
}
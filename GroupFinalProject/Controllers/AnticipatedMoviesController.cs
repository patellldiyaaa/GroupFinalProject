
using GroupFinalProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GroupFinalProject.Controllers
{
    public class AnticipatedMoviesController : Controller
    {
        private readonly MovieDbContext _context;

        public AnticipatedMoviesController(MovieDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var anticipatedMovies = await _context.Movies
                .Include(movie => movie.Genre)
                .Include(movie => movie.Director)
                .Include(movie => movie.Studio)
                .Where(movie => movie.IsAnticipated)
                .OrderBy(movie => movie.ReleaseDate == null)
                .ThenBy(movie => movie.ReleaseDate)
                .ThenBy(movie => movie.ReleaseYear)
                .ThenBy(movie => movie.Title)
                .AsNoTracking()
                .ToListAsync();

            return View(anticipatedMovies);
        }
    }
}

using MovieCatalog.Models;
using MovieCatalog.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace MovieCatalog.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MovieService _service;
        private readonly ILogger<MoviesController> _logger;

        public MoviesController(MovieService service, ILogger<MoviesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // GET /Movies
        public IActionResult Index()
        {
            _logger.LogInformation("Index view accessed");
            var movies = _service.Get();
            return View(movies);
        }

        // GET /Movies/Create
        [Authorize]
        public IActionResult Create()
        {
            _logger.LogInformation("Create view accessed");
            return View();
        }

        // POST /Movies/Create
        [Authorize]
        [HttpPost]
        public IActionResult Create(Movie movie)
        {
            if (ModelState.IsValid)
            {
                _service.Create(movie);
                _logger.LogInformation("Added movie: {Title}", movie.Title);
                return RedirectToAction(nameof(Index));
            }
            _logger.LogWarning("Failed to create movie, invalid model state");
            return View(movie);
        }

        // GET /Movies/Edit/{id}
        [Authorize]
        public IActionResult Edit(string id)
        {
            _logger.LogInformation("Edit view accessed for movie ID: {Id}", id);
            var movie = _service.Get(id);
            if (movie == null)
            {
                _logger.LogWarning("Movie not found: {Id}", id);
                return NotFound();
            }
            return View(movie);
        }

        // POST /Movies/Edit/{id}
        [Authorize]
        [HttpPost]
        public IActionResult Edit(string id, Movie movie)
        {
            if (id != movie.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var existing = _service.Get(id);
                if (existing == null)
                {
                    _logger.LogWarning("Movie not found for update: {Id}", id);
                    return NotFound();
                }

                movie.Id = id;
                _service.Update(id, movie);
                _logger.LogInformation("Updated movie: {Title} (ID: {Id})", movie.Title, id);
                return RedirectToAction(nameof(Index));
            }
            _logger.LogWarning("Failed to update movie, invalid model state");
            return View(movie);
        }

        // GET /Movies/Delete/{id}
        [Authorize]
        public IActionResult Delete(string id)
        {
            _logger.LogInformation("Delete view accessed for movie ID: {Id}", id);
            var movie = _service.Get(id);
            if (movie == null)
            {
                _logger.LogWarning("Movie not found: {Id}", id);
                return NotFound();
            }
            return View(movie);
        }

        // POST /Movies/Delete/{id}
        [Authorize]
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(string id)
        {
            var movie = _service.Get(id);
            if (movie == null)
            {
                _logger.LogWarning("Movie not found for deletion: {Id}", id);
                return NotFound();
            }

            _service.Remove(id);
            _logger.LogInformation("Deleted movie: {Title} (ID: {Id})", movie.Title, id);
            return RedirectToAction(nameof(Index));
        }
    }
}

using System.Diagnostics;
using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Mvc;
using Mission06_Clement.Models;

namespace Mission06_Clement.Controllers
{
    // Controller for home, Joel, movie form, movie table, edit, and delete actions.
    public class HomeController : Controller
    {
        // Database context for the movie collection and categories.
        private MovieCollectionContext _context;

        // Injects the movie collection context for database access.
        public HomeController(MovieCollectionContext temp)
        {
            _context = temp;
        }

        // Displays the home page.
        public IActionResult Index()
        {
            return View();
        }

        // Displays the "Get to Know Joel" page.
        public IActionResult Joel()
        {
            return View();
        }

        // Shows the form to enter a new movie (GET). Loads categories for the dropdown and a blank movie.
        [HttpGet]
        public IActionResult enterMovies()
        {
            ViewBag.Categories = _context.Categories
                .OrderBy(x => x.CategoryName)
                .ToList();
            return View("enterMovies", new Movie());
        }

        // Saves the submitted movie and shows the confirmation page (POST). Re-displays form if validation fails.
        [HttpPost]
        public IActionResult enterMovies(Movie response)
        {
            if (!ModelState.IsValid)
            {
                return View(response);
            }
            _context.Movies.Add(response);
            _context.SaveChanges();
            return View("Confirmation", response);
        }

        // Lists all movies in the collection in a table with Edit and Delete links.
        public IActionResult MovieTable()
        {
            var movies = _context.Movies.ToList();
            return View(movies);
        }

        // Shows the movie form pre-filled with the selected movie for editing (GET).
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var recordToEdit = _context.Movies
                .Single(x => x.MovieId == id);
            ViewBag.Categories = _context.Categories
                .OrderBy(x => x.CategoryName)
                .ToList();
            return View("enterMovies", recordToEdit);
        }

        // Updates the movie in the database and redirects to the movie table (POST).
        [HttpPost]
        public IActionResult Edit(Movie updateInfo)
        {
            _context.Update(updateInfo);
            _context.SaveChanges();
            return RedirectToAction("MovieTable");
        }

        // Shows the delete confirmation page for the selected movie (GET).
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var recordToDelete = _context.Movies
                .Single(x => x.MovieId == id);
            return View(recordToDelete);
        }

        // Removes the movie from the database and redirects to the movie table (POST).
        [HttpPost]
        public IActionResult Delete(Movie movie)
        {
            _context.Movies.Remove(movie);
            _context.SaveChanges();
            return RedirectToAction("MovieTable");
        }
    }
}

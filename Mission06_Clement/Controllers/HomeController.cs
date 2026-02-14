using System.Diagnostics;
using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Mvc;
using Mission06_Clement.Models;

namespace Mission06_Clement.Controllers
{
    // Main controller for the home section of the app (index, Joel, add movies).
    public class HomeController : Controller
    {
        // Database context for the movie collection.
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

        // Shows the form to enter a new movie (GET).
        [HttpGet]
        public IActionResult enterMovies()
        {
            return View();
        }

        // Saves the submitted movie and shows the confirmation page (POST).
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
    }
}

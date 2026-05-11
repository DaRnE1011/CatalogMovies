using CatalogMovies.Models;
using CatalogMovies.Services;
using Microsoft.EntityFrameworkCore;
using CatalogMovies.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CatalogMovies.Pages
{
    public class MyCatalogModel : PageModel
    {
        private readonly IMovieService _movieService;
        private readonly ICurrentUserService _currentUserService;

        public MyCatalogModel(IMovieService movieService, ICurrentUserService currentUserService)
        {
            _movieService = movieService;
            _currentUserService = currentUserService;
        }

        public List<Movie> Movies { get; set; } = new();
        public int MyMoviesCount { get; private set; }
        public int MyCatalogCount { get; set; }
        public string CurrentUserName {  get; set; } = string.Empty;
        public IActionResult OnGet()
        {
            var user = _currentUserService.GetCurrentUser(HttpContext);

            if (user == null)
            {
                return RedirectToPage("/index");
            }

            LoadMyMovie(user.Id);
            return Page();
        }

        public IActionResult OnPostDelete(int itemid)
        {
            var userId = _currentUserService.GetCurrentUserId(HttpContext);

            if(userId == null)
            {
                Console.WriteLine("\n\n\n\n\nUSER ID ERROR\n\n\n\n\n");
                return RedirectToPage("/Index");
            }

            var movie = _movieService.GetMovieById(itemid);

            if(movie == null)
            {
                Console.WriteLine($"\n\n\n\n\nCATALOG ID ERROR:{itemid}\n\n\n\n\n");
                return RedirectToPage("/Index");
            }

            _movieService.DeleteMovie(movie);

            return RedirectToPage();
        }

        private void LoadMyMovie(int userId)
        {
            MyMoviesCount = Movies.Count;
        }
    }
}

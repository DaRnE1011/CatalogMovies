using CatalogMovies.Models;
using CatalogMovies.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CatalogMovies.Pages
{
    public class EditCatalogModel : PageModel
    {
        private readonly IMovieService _movieService;
        private readonly ICurrentUserService _currentUserService;

        public EditCatalogModel(IMovieService movieService, ICurrentUserService currentUserService)
        {
            _movieService = movieService;
            _currentUserService = currentUserService;
        }
        [BindProperty]
        public string Title { get; set; } = string.Empty;
        [BindProperty]
        public string Description { get; set; } = string.Empty;
        [BindProperty]
        public string Category { get; set; } = string.Empty;
        [BindProperty]
        public string Status { get; set; } = "Оценка";
        public List<Movie> Movies { get; set; } = new();
        public int TotalMoviesCount { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string> Categories { get; } = new()
        {
            "Хоррор",
            "Экшн",
            "Детектив",
            "Исторический",
            "Фантастика",
            "Романтика",
            "Комедия"
        };
        public List<string> Statuses { get; } = new()
        {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"
        };

        public IActionResult OnGet(int Id)
        {
            var userId = _currentUserService.GetCurrentUserId(HttpContent);

            if(userId == null)
            {
                return RedirectToPage("/Index");
            }

            var movie = _movieService.GetMovieById(Id);

            if(movie == null)
            {
                return RedirectToPage("/Catalog");
            }

            Id = userId.Value;
            title = movie.Title
        }
    }
}

using CatalogMovies.Models;
using CatalogMovies.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CatalogMovies.Pages
{
    public class ProjectsModel : PageModel
    {
        private readonly IMovieService _movieService;
        private readonly ICurrentUserService _currentUserService;

        public ProjectsModel(IMovieService movieService, ICurrentUserService currentUserService)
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
        public void OnGet()
        {
            LoadMovies();
        }

        public IActionResult OnPostAdd()
        {
            var userId = _currentUserService.GetCurrentUserId(HttpContext);

            if (userId == null)
            {
                return Redirect("/Index");
            }
            if (string.IsNullOrEmpty(Title) ||
                    string.IsNullOrEmpty(Description) ||
                    string.IsNullOrEmpty(Category) ||
                    string.IsNullOrEmpty(Status))
            {
                Message = "Заполните все поля.";
                LoadMovies();
                return Page();
            }
            var movie = new Movie
            {
                Title = Title,
                Description = Description,
                Category = Category,
            };
            _movieService.AddMovie(movie);
            return RedirectToPage();
        }

        private void LoadMovies()
        {
            Movies = _movieService.GetAllMovies();
            TotalMoviesCount = Movies.Count;
        }
    }
}

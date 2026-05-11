using CatalogMovies.Models;

namespace CatalogMovies.Services
{
    public interface IMovieService
    {
        List<Movie> GetAllMovies();
        void AddMovie(Movie movie);
        void UpdateMovie(Movie movie);
        void DeleteMovie(Movie movie);
        bool MovieExists(int id);
        Movie? GetMovieById(int id);
    }
}

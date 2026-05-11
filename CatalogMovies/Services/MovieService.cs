using CatalogMovies.Data;
using CatalogMovies.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogMovies.Services
{
    public class MovieService : IMovieService
    {
        private readonly AppDbContext _context;
        public MovieService(AppDbContext context)
        {
            _context = context;
        } 
        public void AddMovie(Movie movie)
        {
            _context.Movies.Add(movie);
            _context.SaveChanges();
        }
        public void UpdateMovie(Movie movie)
        {
            _context.Movies.Update(movie);
            _context.SaveChanges();
        }
        public void DeleteMovie(Movie movie)
        {
            _context.Movies.Remove(movie);
            _context.SaveChanges();
        }
        public bool MovieExists(int id)
        {
            return _context.Movies.Any(p => p.Id == id);
        }

        public List<Movie> GetAllMovies()
        {
            return _context.Movies
            .Include(p => p.Id)
            .ToList();
        }

        public Movie? GetMovieById(int id)
        {
            return _context.Movies
            .FirstOrDefault(p => p.Id == id);
        }
    }
}

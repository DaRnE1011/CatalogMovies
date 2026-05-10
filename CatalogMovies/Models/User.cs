namespace CatalogMovies.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string HashPassword { get; set; } = string.Empty;

        public List<Movie> Movies { get; set; } = new List<Movie>();
    }
}

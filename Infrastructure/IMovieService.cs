using Domain;

namespace Infrastructure;

public interface IMovieService
{
    public List<Movie> GetAllMovies();
    public Movie? GetMovieById(int id);
    public void AddMovie(Movie movie);
    public void UpdateMovie(Movie movie);
    public void DeleteMovie(int id);
}

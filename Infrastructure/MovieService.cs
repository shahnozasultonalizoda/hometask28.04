using Dapper;
using Domain;
using Npgsql;

namespace Infrastructure;

public class MovieService : IMovieService
{
    const string connectionstring = "Host=localhost;Database=Film;Username=postgres;Password=america2025";
    public void AddMovie(Movie movie)
    {
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        var sql = @"insert into movies(Title,Director,Year)
                    values(@Title,@Director,@Year)";
        connection.Execute(sql , movie);
    }

    public void DeleteMovie(int id)
    {
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        var sql = "delete from movies where id = @id";

        connection.Execute(sql ,new{Id = id});
    }

    public List<Movie> GetAllMovies()
    {
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        var sql = "select * from movies";

       return connection.Query<Movie>(sql).ToList();
    }

    public Movie? GetMovieById(int id)
    {
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        var sql = @"select * from movies where id = @id";
        return connection.QueryFirstOrDefault<Movie>(sql, new { Id = id });
    }

    public void UpdateMovie(Movie movie)
    {
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        var sql = @"update movies set 
                        Title=@Title,
                        Director=@Director,
                        Year=@Year
                        where id = @id";
        connection.Execute(sql,movie);
    }

}

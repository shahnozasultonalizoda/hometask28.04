using Domain;
using Infrastructure;

var mvservice = new MovieService();

//get


// var moviee = mvservice.GetAllMovies();

// foreach (var item in moviee)
// {
//     System.Console.WriteLine($"{item.Id}  |  {item.Title}  |  {item.Director}  {item.Year}");
// }

//add

// var movoe = new Movie
// {
//     Title = "Gladiator",
//     Director = "Ridley Scott",
//     Year = 2000
// };

// mvservice.AddMovie(movoe);


// var movie = new Movie
// {
//     Title = "dlsknckcn",
//     Director = "dkncskj",
//     Year = 2021
// };

// mvservice.AddMovie(movie);

//delete

// System.Console.WriteLine("napishi id dla udalenie: ");
// int id = Convert.ToInt32(Console.ReadLine());

// mvservice.DeleteMovie(id);


//update

// var movie = new Movie
// {
//     Id = 11,
//     Title = "dkcns",
//     Director =",dsmnc",
//     Year = 2001
// };

// mvservice.UpdateMovie(movie);

//getbyid

System.Console.WriteLine("viberite id");
int id = Convert.ToInt32(Console.ReadLine());
Movie movie = mvservice.GetMovieById(id);

if(movie != null)
{
    System.Console.WriteLine($"{movie.Title} | {movie.Director} | {movie.Year}");
}
else 
{   
    System.Console.WriteLine("id ne sushustvuet");
}


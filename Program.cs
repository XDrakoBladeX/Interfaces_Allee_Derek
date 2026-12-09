using System;

// Interface defining the required properties and method
interface IGenre
{
    string ESRB { get; set; }
    string Genre { get; set; }
    string Title { get; set; }

    string Describe();
}

// Game class implementing the IGenre interface
class Game : IGenre
{
    // Automatic properties
    public string ESRB { get; set; }
    public string Genre { get; set; }
    public string Title { get; set; }

    // Constructor
    public Game(string genre, string esrb, string title)
    {
        Genre = genre;
        ESRB = esrb;
        Title = title;
    }

    // Starts the game
    public void PlayGame()
    {
        Console.WriteLine("Game is Starting");
    }

    // Implements the interface method
    public string Describe()
    {
        return $"{Title} is a {Genre} game rated {ESRB}.";
    }
}

// Movie class implementing the IGenre interface
class Movie : IGenre
{
    // Automatic properties
    public string ESRB { get; set; }
    public string Genre { get; set; }
    public string Title { get; set; }

    // Constructor
    public Movie(string genre, string esrb, string title)
    {
        Genre = genre;
        ESRB = esrb;
        Title = title;
    }

    // Starts the movie
    public void PlayMovie()
    {
        Console.WriteLine("Movie is Starting, Ssssshhhhh");
    }

    // Implements the interface method
    public string Describe()
    {
        return $"{Title} is a {Genre} movie rated {ESRB}.";
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Create and describe the game object
        Game game = new Game("FPS", "M", "Call of Battle");

        Console.WriteLine(game.Describe());
        game.PlayGame();

        // Add a blank line between outputs
        Console.WriteLine();

        // Create and describe the movie object
        Movie movie = new Movie("Horror", "R", "Night Terrors");

        Console.WriteLine(movie.Describe());
        movie.PlayMovie();
    }
}
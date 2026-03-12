using System.Reflection;

namespace projectuml;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        Director director1 = new Director("Christopher Nolan", 50, "United Kingdom");
        director1.Display();
        Movie movie1 = new Movie("Inception", 148, director1);
        movie1.Display();
        Movie movie2 = new Movie("The Dark Knight", 152, director1);
        movie2.Display();
        Movie movie3 = new Movie("Interstellar", 169, director1);
        movie3.Display();
        Playlist playlist1 = new Playlist("My Favorite Movies");
        playlist1.AddMovie(movie1);
        playlist1.AddMovie(movie2);
        playlist1.Display();



    }
}

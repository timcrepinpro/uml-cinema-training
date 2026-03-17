using System.Reflection;

namespace projectuml;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        Director director1 = new Director("Christopher Nolan", 50, "United Kingdom");
        director1.Display();
        Studio studio1 = new Studio("Warner Bros.", "Los Angeles");
        studio1.Display();
        Movie movie1 = new Movie("Inception", 148, director1, studio1);
        movie1.Display();
        Movie movie2 = new Movie("The Dark Knight", 152, director1, studio1);
        movie2.Display();
        Movie movie3 = new Movie("Interstellar", 169, director1, studio1);
        movie3.Display();
        Playlist playlist1 = new Playlist("My Favorite Movies");
        playlist1.AddMovie(movie1);
        playlist1.AddMovie(movie2);
        playlist1.Display();
        Serie serie1 = new Serie("Game of Thrones", 8);
        serie1.Display();
        Serie serie2 = new Serie("Stranger Things", 4);
        serie2.Display();
        Serie serie3 = new Serie("The Walking Dead", 11);
        serie3.Display();
        Viewer viewer1 = new Viewer("John","Doe" ,"john.doe@example.com");
        Watchlist watchlist1 = new Watchlist("My Watchlist", viewer1);
        watchlist1.AddItem("Inception");
        watchlist1.AddItem("The Dark Knight");
        



    }
}

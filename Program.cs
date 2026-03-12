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



    
    }
}

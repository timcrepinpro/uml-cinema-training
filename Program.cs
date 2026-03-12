using System.Reflection;

namespace projectuml;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        Movie movie1 = new Movie("Inception", 148);
        movie1.Display();

        Director director1 = new Director("Christopher Nolan", 50, "United Kingdom");
        director1.Display();
    }
}

class Movie
{
    private string title;
    private int duration;
    private Director director;
    private Studio studio;
    public Movie(string title, int duration, Director director, Studio studio)
    {
        this.title = title;
        this.duration = duration;
        this.director = director;
        this.studio = studio;
    }
    public void Display()
    {  
        Console.WriteLine($"Title: {this.title}, Duration: {this.duration} minutes");
        Console.WriteLine("Director:");
        this.director.Display();
        Console.WriteLine("Studio:");
        this.studio.Display();
        Console.WriteLine();
    }
}
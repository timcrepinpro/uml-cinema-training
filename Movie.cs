class Movie
{
    private string title { get; }
    private int duration { get; }
    private Director director { get; }
    private Studio studio { get; }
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
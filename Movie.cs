class Movie
{
    private string title;
    private int duration;
    private Director director;
    public Movie(string title, int duration, Director director)
    {
        this.title = title;
        this.duration = duration;
        this.director = director;
    }
    public void Display()
    {  
        Console.WriteLine($"Title: {this.title}, Duration: {this.duration} minutes");
        Console.WriteLine("Director:");
        this.director.Display();
    }
}
class Movie
{
    private string title;
    private int duration;
    public Movie(string title, int duration)
    {
        this.title = title;
        this.duration = duration;
    }
    public void Display()
    {  
        Console.WriteLine($"Title: {this.title}, Duration: {this.duration} minutes");
    }
}
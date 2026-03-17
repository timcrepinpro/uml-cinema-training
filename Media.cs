class Media
{
    private string title;
    private int duration;
    public Media(string title, int duration)
    {
        this.title = title;
        this.duration = duration;
    }
    public void Display()
    {
        Console.WriteLine($"Title: {this.title}, Duration: {this.duration} minutes");
    }
}
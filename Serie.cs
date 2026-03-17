class Serie
{
    private Media title;
    private int seasons;
    public Serie(string title, int seasons)
    {
        this.title = new Media(title, 0); // Assuming a default duration of 0 for series
        this.seasons = seasons;
    }
    public void Display()
    {
        Console.WriteLine($"Title: {this.title}, Seasons: {this.seasons}");
    }
}
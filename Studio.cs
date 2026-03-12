class Studio
{
    private string name;
    private string city;
    public Studio(string name, string city)
    {
        this.name = name;
        this.city = city;
    }
    public void Display()
    {
        Console.WriteLine($"Studio: {name}, City: {city}");
    }
}
    

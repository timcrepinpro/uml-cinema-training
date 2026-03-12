class Director
{
    private string name;
    private int age;
    private string country;
    public Director(string name, int age, string country)
    {
        this.name = name;
        this.age = age;
        this.country = country;
    }
    public void Display()
    {  
        Console.WriteLine($"Name: {this.name}, Age: {this.age} years");
    }
}   
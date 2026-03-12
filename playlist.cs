class Playlist
{
    private string name;
    private List<Movie> movies;

    public Playlist(string name)
    {
        this.name = name;
        this.movies = new List<Movie>();
    }

    public void AddMovie(Movie movie)
    {
        movies.Add(movie);
    }

    public void Display()
    {
        Console.WriteLine($"Playlist: {name}");
        foreach (var movie in movies)
        {
            movie.Display();
        }
    }
}
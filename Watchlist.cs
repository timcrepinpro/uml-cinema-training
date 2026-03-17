class Watchlist
{
    Viewer Owner { get; }
    public string Name { get; }
    public List<string>  Items { get; }

    public Watchlist(string name, Viewer owner)
    {
        Name = name;
        Owner = owner;
        Items = new List<string>();
    }

    public void AddItem(string item)
    {
        Items.Add(item);
    }

    public void RemoveItem(string item)
    {
        Items.Remove(item);
    }
}

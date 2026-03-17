class Viewer
{
    private string fistName { get; }
    private string lastName { get; }
    private string email { get; }
    public Viewer(string fistName, string lastName, string email)
    {
        this.fistName = fistName;
        this.lastName = lastName;
        this.email = email;
    }
}
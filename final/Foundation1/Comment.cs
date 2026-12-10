public class Comment
{
    // ------------------------------------
    // Define member variables.
    // ------------------------------------

    private string _name;
    private string _text;

    // ------------------------------------
    // Define methods.
    // ------------------------------------

    public Comment(string name, string text)
    {
        _name = name;
        _text = text;
    }

    public void Display()
    {
        Console.WriteLine($"    {_name}:");
        Console.WriteLine($"        {_text}");
        Console.WriteLine();
    }
}
public class Video
{
    // ------------------------------------
    // Define member variables.
    // ------------------------------------

    private string _title;
    private string _author;
    private string _length;
    private List<Comment> _comments;

    // ------------------------------------
    // Define methods.
    // ------------------------------------

    public Video(
        string title,
        string author,
        string length,
        List<Comment> comments)
    {
        _title = title;
        _author = author;
        _length = length;
        _comments = comments;
    }

    public void StoreComment(Comment comment)
    {
        _comments.Add(comment);
    }

    private int GetNumberOfComments()
    {
        int numberOfComments = _comments.Count;
        return numberOfComments;
    }

    public void Display()
    {
        int numberOfComments = GetNumberOfComments();

        // Display the video information.
        Console.WriteLine($"Title: {_title}");
        Console.WriteLine($"Creator: {_author}");
        Console.WriteLine($"Length: {_length}");
        Console.WriteLine($"Number of Comments: {numberOfComments}");

        Console.WriteLine();

        // Print out each comment.
        Console.WriteLine("Comments:");
        foreach (Comment comment in _comments)
        {
            comment.Display();
        }

        Console.WriteLine();
        Console.WriteLine();
    }
}
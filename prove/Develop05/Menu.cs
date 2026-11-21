class Menu
{
    // ---------------------------------------
    // Define member variables.
    // ---------------------------------------

    // A list of options that the menu will be built from.
    private List<string> _options;
    private InputVerifier verifier = new InputVerifier();

    // ---------------------------------------
    // Define methods.
    // ---------------------------------------
    public Menu(List<string> options)
    {
        _options = options;
    }

    public void ShowMenu()
    {
        Console.WriteLine("Menu Options: ");

        for (int index = 0; index < _options.Count(); index++)
        {
            Console.WriteLine($"{index + 1}: {_options[index]}");
        }
    }

    public int GetResponse(string message)
    {
        bool done = false;
        int number = 0;

        Console.WriteLine(message);
        
        while (!done)
        {
            string response = Console.ReadLine();
            if (verifier.IntVerifier(response, "Please select an option from the menu", 1, _options.Count))
            {
                number = int.Parse(response);
                done = true;
            }
        }

        return number;
    }
}
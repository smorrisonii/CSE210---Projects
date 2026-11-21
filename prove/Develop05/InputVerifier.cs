class InputVerifier
{
    public bool IntVerifier(string response, string errorMessage, int min, int max)
    {
        if (int.TryParse(response, out int number))
        {
            if (number >= min && number <= max)
            {
                return true;
            }
            else
            {
                Console.WriteLine(errorMessage);
                return false;
            }
        }
        else
        {
            Console.WriteLine(errorMessage);
            return false;
        }
    }
}
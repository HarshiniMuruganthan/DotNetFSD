
namespace FacilityCare.Utilities;

public static class InputHelper
{
    public static int ReadInteger(string message)
    {
        while (true)
        {
            Console.Write(message);

            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value))
            {
                return value;
            }

            Console.WriteLine("Invalid input! Please enter a valid number.");
        }
    }

    public static bool ReadYesNo(string message)
    {
        while (true)
        {
            Console.Write(message);

            string? input = Console.ReadLine()?.Trim().ToLower();

            if (input == "y" || input == "yes")
                return true;

            if (input == "n" || input == "no")
                return false;

            Console.WriteLine("Please enter Y or N.");
        }
    }
}

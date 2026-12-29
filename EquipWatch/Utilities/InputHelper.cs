
using EquipWatch.Models;

namespace EquipWatch.Utilities;

public static class InputHelper
{
    public static int ReadInteger(string message)
    {
        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out int value))
                return value;

            Console.WriteLine("Invalid input. Enter a valid number.");
        }
    }

    public static string ReadText(string message)
    {
        while (true)
        {
            Console.Write(message);

            string? value = Console.ReadLine()?.Trim();

            if (!string.IsNullOrWhiteSpace(value))
                return value;

            Console.WriteLine("Input cannot be empty.");
        }
    }

    public static EquipmentStatus ReadStatus()
    {
        while (true)
        {
            Console.WriteLine("\nAvailable Equipment Statuses:");

            foreach (EquipmentStatus item in Enum.GetValues<EquipmentStatus>())
            {
                Console.WriteLine($"- {item}");
            }

            string input = ReadText("Enter new status: ");

            if (Enum.TryParse(input, true, out EquipmentStatus selectedStatus) &&
                Enum.IsDefined(selectedStatus))
            {
                return selectedStatus;
            }

            Console.WriteLine("Invalid equipment status. Try again.");
        }
    }
}

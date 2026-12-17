namespace VTSPlugin.Tooling;

public static class Input
{
    public static bool Approve(string message)
    {
        Console.WriteLine(message);
        Console.Write($"Do you wish to proceed? (y/n): ");
        var key = Console.ReadKey();
        Console.WriteLine();
        if (key.Modifiers.HasFlag(ConsoleModifiers.Control) && key.KeyChar == 'c')
        {
            Console.WriteLine($"Close input detected.");
            return false;
        }

        if (key.KeyChar == 'y')
        {
            return true;
        }
        if (key.KeyChar == 'n')
        {
            return false;
        }

        Console.WriteLine($"Unknown input: {key.KeyChar}");
        PressAnyKeyToContinue();
        return false;
    }

    public static void PressAnyKeyToContinue()
    {
        Console.Write($"Press any key to continue...");
        Console.ReadKey();
        Console.WriteLine();
    }

    public static void PressEnterToExit()
    {
        Console.Write($"Press enter to exit...");
        Console.ReadLine();
        Console.WriteLine();
    }
}

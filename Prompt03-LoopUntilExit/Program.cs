Console.WriteLine("Type commands. Enter 'exit' to stop.");
Console.WriteLine();

string command = string.Empty;

while (!string.Equals(command, "exit", StringComparison.OrdinalIgnoreCase))
{
    Console.Write("Command: ");
    command = Console.ReadLine() ?? string.Empty;

    if (!string.Equals(command, "exit", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine($"You typed: {command}");
    }
}

Console.WriteLine("The loop has finished.");

Console.WriteLine("Type something and I will echo it back.");
Console.WriteLine("Type 'exit' to stop.");
Console.WriteLine();

while (true)
{
    Console.Write("Input: ");
    string input = Console.ReadLine() ?? string.Empty;

    // break ends the loop immediately when the exit word is entered.
    if (string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Exit command received. Stopping the loop.");
        break;
    }

    Console.WriteLine($"Echo: {input}");
}

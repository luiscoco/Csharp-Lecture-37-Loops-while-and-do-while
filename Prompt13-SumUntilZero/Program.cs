Console.WriteLine("Enter numbers to add them together.");
Console.WriteLine("Enter 0 to stop.");
Console.WriteLine();

int sum = 0;
int number;

do
{
    Console.Write("Number: ");
    string input = Console.ReadLine() ?? string.Empty;

    if (int.TryParse(input, out number))
    {
        sum += number;
    }
    else
    {
        Console.WriteLine("That is not a valid whole number. Try again.");
        number = int.MinValue;
    }
}
while (number != 0);

Console.WriteLine($"Final sum: {sum}");

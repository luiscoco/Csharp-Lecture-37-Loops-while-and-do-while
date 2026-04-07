Console.WriteLine("Enter a number greater than 0.");
Console.WriteLine();

int validNumber = 0;
bool isValid = false;

while (!isValid)
{
    Console.Write("Number: ");
    string input = Console.ReadLine() ?? string.Empty;

    if (int.TryParse(input, out validNumber) && validNumber > 0)
    {
        isValid = true;
    }
    else
    {
        Console.WriteLine("That is not a valid positive number. Try again.");
    }
}

Console.WriteLine($"Success! You entered {validNumber}.");

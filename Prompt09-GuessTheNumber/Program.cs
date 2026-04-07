Console.WriteLine("Guess the secret number from 1 to 10.");
Console.WriteLine();

const int secretNumber = 7;
int attempts = 0;
bool isCorrect = false;

while (!isCorrect)
{
    Console.Write("Your guess: ");
    string input = Console.ReadLine() ?? string.Empty;

    if (!int.TryParse(input, out int guess))
    {
        Console.WriteLine("Please enter a valid whole number.");
        continue;
    }

    attempts++;

    if (guess > secretNumber)
    {
        Console.WriteLine("Too high");
    }
    else if (guess < secretNumber)
    {
        Console.WriteLine("Too low");
    }
    else
    {
        Console.WriteLine("Correct");
        isCorrect = true;
    }
}

Console.WriteLine($"Total valid attempts: {attempts}");

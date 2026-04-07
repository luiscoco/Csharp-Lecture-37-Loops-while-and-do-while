Console.WriteLine("Multiplication table of 5");
Console.WriteLine();

// Start at 1 because the table begins with 5 x 1.
int multiplier = 1;

// Keep looping until 10 is reached.
while (multiplier <= 10)
{
    // Calculate the current result.
    int result = 5 * multiplier;

    // Print the line in a clear format.
    Console.WriteLine($"5 x {multiplier} = {result}");

    // Move to the next multiplier.
    multiplier++;
}

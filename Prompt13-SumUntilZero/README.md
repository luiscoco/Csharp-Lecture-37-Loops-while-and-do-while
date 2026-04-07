# Prompt 13: Sum Until Zero

## Project Content

This console app keeps asking the user for numbers, adds them together, and stops when the user enters `0`.

## Main Code Snippet

```csharp
int sum = 0;
int number;

do
{
    if (int.TryParse(Console.ReadLine(), out number))
    {
        sum += number;
    }
}
while (number != 0);
```

## Code Snippet Explanation

- `sum` stores the running total.
- The `do-while` loop guarantees that the user is prompted at least once.
- `int.TryParse` safely handles invalid input.
- Entering `0` ends the loop, and adding `0` does not change the final sum.

## Project Files

- `Program.cs`: the summing loop and final total output.
- `Prompt13-SumUntilZero.csproj`: the `.NET 10` console project file.

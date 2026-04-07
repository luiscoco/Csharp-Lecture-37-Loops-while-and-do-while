# Prompt 11: Multiplication Table

## Project Content

This console app prints the multiplication table of `5` from `5 x 1` to `5 x 10`.

## Main Code Snippet

```csharp
int multiplier = 1;

while (multiplier <= 10)
{
    int result = 5 * multiplier;
    Console.WriteLine($"5 x {multiplier} = {result}");
    multiplier++;
}
```

## Code Snippet Explanation

- `multiplier` is the changing value in the table.
- `multiplier <= 10` keeps the loop running for ten lines.
- `result` stores the multiplication answer for the current row.
- String interpolation formats the output clearly as `5 x n = result`.

## Project Files

- `Program.cs`: the multiplication table example with comments.
- `Prompt11-MultiplicationTable.csproj`: the `.NET 10` console project file.

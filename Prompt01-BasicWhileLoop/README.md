# Prompt 01: Basic While Loop

## Project Content

This console app introduces a simple `while` loop that prints the numbers `1` through `5`.

## Main Code Snippet

```csharp
int counter = 1;

while (counter <= 5)
{
    Console.WriteLine(counter);
    counter++;
}
```

## Code Snippet Explanation

- `counter` is the loop variable and starts at `1`.
- `counter <= 5` is the condition checked before each iteration.
- `Console.WriteLine(counter)` prints the current number on its own line.
- `counter++` increases the value so the loop can eventually stop.

## Project Files

- `Program.cs`: the runnable example for the basic `while` loop.
- `Prompt01-BasicWhileLoop.csproj`: the `.NET 10` console project file.

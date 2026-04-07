# Prompt 08: Infinite Loop With Break

## Project Content

This console app uses `while (true)` to keep asking for input and uses `break` to stop when the user types `exit`.

## Main Code Snippet

```csharp
while (true)
{
    string input = Console.ReadLine() ?? string.Empty;

    if (input == "exit")
    {
        break;
    }

    Console.WriteLine(input);
}
```

## Code Snippet Explanation

- `while (true)` creates a loop with no automatic ending condition.
- The `if` statement checks for the stop word.
- `break` ends the loop immediately.
- The full app also echoes the user input and includes comments explaining why `break` is needed.

## Project Files

- `Program.cs`: the infinite loop example with `break`.
- `Prompt08-InfiniteLoopWithBreak.csproj`: the `.NET 10` console project file.

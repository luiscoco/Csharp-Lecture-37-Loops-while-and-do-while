# Prompt 03: Loop Until Exit

## Project Content

This console app keeps asking the user for a command until the user types `exit`.

## Main Code Snippet

```csharp
string command = string.Empty;

while (!string.Equals(command, "exit", StringComparison.OrdinalIgnoreCase))
{
    Console.Write("Command: ");
    command = Console.ReadLine() ?? string.Empty;
}
```

## Code Snippet Explanation

- `command` stores the latest input from the user.
- `string.Equals(..., StringComparison.OrdinalIgnoreCase)` makes the check case-insensitive.
- The condition uses `!` so the loop keeps running while the command is not `exit`.
- The full project also echoes non-exit commands to make the interaction easier to follow.

## Project Files

- `Program.cs`: the command loop and completion message.
- `Prompt03-LoopUntilExit.csproj`: the `.NET 10` console project file.

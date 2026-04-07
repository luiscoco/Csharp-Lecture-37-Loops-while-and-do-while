# Prompt 07: Menu System With Do-While

## Project Content

This console app shows a simple menu and keeps repeating it until the user chooses `3` to exit.

## Main Code Snippet

```csharp
string choice;

do
{
    choice = Console.ReadLine() ?? string.Empty;

    switch (choice)
    {
        case "1":
        case "2":
        case "3":
            break;
    }
}
while (choice != "3");
```

## Code Snippet Explanation

- `choice` stores the menu selection.
- `do-while` is a natural fit because the menu should show at least once.
- `switch` separates the responses for each option.
- `choice != "3"` keeps the menu open until the exit option is selected.

## Project Files

- `Program.cs`: the full menu, messages, and loop logic.
- `Prompt07-MenuSystemWithDoWhile.csproj`: the `.NET 10` console project file.

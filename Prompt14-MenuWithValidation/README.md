# Prompt 14: Menu With Validation

## Project Content

This console app shows a three-option menu, validates invalid input, and repeats until the user chooses `Exit`.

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
        default:
            break;
    }
}
while (choice != "3");
```

## Code Snippet Explanation

- `choice` stores the selected menu option.
- `do-while` makes the menu repeat until the exit option is chosen.
- `switch` is used to separate the action for each case.
- The `default` case is where invalid input is handled in the full project.

## Project Files

- `Program.cs`: the menu loop, validation message, and sample menu actions.
- `Prompt14-MenuWithValidation.csproj`: the `.NET 10` console project file.

# Prompt 04: Input Validation Loop

## Project Content

This console app asks the user for a number greater than `0` and keeps asking until the input is valid.

## Main Code Snippet

```csharp
int validNumber = 0;
bool isValid = false;

while (!isValid)
{
    string input = Console.ReadLine() ?? string.Empty;

    if (int.TryParse(input, out validNumber) && validNumber > 0)
    {
        isValid = true;
    }
}
```

## Code Snippet Explanation

- `int.TryParse` safely checks whether the text can be converted to an integer.
- `validNumber > 0` makes sure the number is positive.
- `isValid` controls when the loop should stop.
- The full app prints an error message for bad input and a success message when the number is valid.

## Project Files

- `Program.cs`: the validation loop with user feedback.
- `Prompt04-InputValidationLoop.csproj`: the `.NET 10` console project file.

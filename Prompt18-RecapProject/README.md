# Prompt 18: Recap Project

## Project Content

This console app combines several loop topics into one guided recap lesson:

- basic `while` loop
- basic `do-while` loop
- user input loop
- menu loop
- `break` usage

## Main Code Snippet

```csharp
int basicCounter = 1;
while (basicCounter <= 3)
{
    Console.WriteLine(basicCounter);
    basicCounter++;
}

string choice;
do
{
    choice = Console.ReadLine() ?? string.Empty;
}
while (choice != "3");
```

## Code Snippet Explanation

- The first section shows a standard counter-controlled `while` loop.
- The second excerpt shows the menu pattern where `do-while` is a better fit.
- The full app also includes an input loop that waits for `next` and a `while (true)` example that ends with `break`.
- Section comments in `Program.cs` divide the recap into clearly labeled learning blocks.

## Project Files

- `Program.cs`: the complete recap application with five loop sections.
- `Prompt18-RecapProject.csproj`: the `.NET 10` console project file.

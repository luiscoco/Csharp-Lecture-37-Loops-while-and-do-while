# Prompt 15: Convert While to Do-While

## Project Content

This console app shows the same simple counting logic twice: first with `while`, then rewritten with `do-while`.

## Main Code Snippet

```csharp
int whileCounter = 1;
while (whileCounter <= 3)
{
    Console.WriteLine(whileCounter);
    whileCounter++;
}

int doWhileCounter = 1;
do
{
    Console.WriteLine(doWhileCounter);
    doWhileCounter++;
}
while (doWhileCounter <= 3);
```

## Code Snippet Explanation

- Both loops print the same numbers, so the logic is easy to compare.
- The `while` version checks the condition before the body runs.
- The `do-while` version checks the condition after the body runs.
- This project is useful for seeing that matching output does not always mean matching execution flow.

## Project Files

- `Program.cs`: both loop versions and comments explaining the difference.
- `Prompt15-ConvertWhileToDoWhile.csproj`: the `.NET 10` console project file.

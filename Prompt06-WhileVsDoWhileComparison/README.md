# Prompt 06: While vs Do-While Comparison

## Project Content

This console app compares a `while` loop and a `do-while` loop by starting with a condition that is false immediately.

## Main Code Snippet

```csharp
int whileValue = 5;
while (whileValue < 5)
{
    Console.WriteLine("This never runs.");
}

int doWhileValue = 5;
do
{
    Console.WriteLine(doWhileValue);
}
while (doWhileValue < 5);
```

## Code Snippet Explanation

- The `while` loop checks `whileValue < 5` first, so it does not run at all.
- The `do-while` loop runs its body once before checking `doWhileValue < 5`.
- This is the main behavioral difference between the two loop types.
- The full app prints explanation messages before and after both examples.

## Project Files

- `Program.cs`: both comparison examples and their console output messages.
- `Prompt06-WhileVsDoWhileComparison.csproj`: the `.NET 10` console project file.

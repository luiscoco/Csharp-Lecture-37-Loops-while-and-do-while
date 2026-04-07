# Prompt 12: Explain Loops in Comments

## Project Content

This console app starts with beginner-friendly C# comments that explain what `while` and `do-while` loops are, how they differ, and where each one is useful.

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

- The first example shows a `while` loop checking the condition before each iteration.
- The second example shows a `do-while` loop checking the condition after the body runs.
- Both examples print `1`, `2`, and `3`, which makes the syntax difference easier to compare.
- The longer written explanation lives in the comment block at the top of `Program.cs`.

## Project Files

- `Program.cs`: the comment-based explanation plus both runnable examples.
- `Prompt12-ExplainLoopsInComments.csproj`: the `.NET 10` console project file.

# Prompt 05: First Do-While Example

## Project Content

This console app prints the numbers `0` to `4` with a `do-while` loop.

## Main Code Snippet

```csharp
int number = 0;

do
{
    Console.WriteLine(number);
    number++;
}
while (number < 5);
```

## Code Snippet Explanation

- `number` starts at `0`.
- The body of a `do-while` loop runs before the condition is checked.
- `number++` moves the loop forward after each print.
- `number < 5` stops the loop once the value reaches `5`.

## Project Files

- `Program.cs`: the runnable `do-while` example with comments.
- `Prompt05-FirstDoWhileExample.csproj`: the `.NET 10` console project file.

# Prompt 02: Countdown Loop

## Project Content

This console app counts backward from `10` to `1` and then prints `Liftoff!`.

## Main Code Snippet

```csharp
int countdown = 10;

while (countdown >= 1)
{
    Console.WriteLine(countdown);
    countdown--;
}

Console.WriteLine("Liftoff!");
```

## Code Snippet Explanation

- `countdown` starts at `10`.
- The loop continues while the value is still at least `1`.
- `countdown--` subtracts `1` each time through the loop.
- `Liftoff!` prints after the loop ends, which shows where post-loop code runs.

## Project Files

- `Program.cs`: the countdown example and final message.
- `Prompt02-CountdownLoop.csproj`: the `.NET 10` console project file.

# Prompt 09: Guess the Number

## Project Content

This console app asks the user to guess a fixed secret number and gives feedback after each valid guess.

## Main Code Snippet

```csharp
const int secretNumber = 7;
int attempts = 0;
bool isCorrect = false;

while (!isCorrect)
{
    if (!int.TryParse(Console.ReadLine(), out int guess))
    {
        continue;
    }

    attempts++;
}
```

## Code Snippet Explanation

- `secretNumber` stores the value the user is trying to guess.
- `int.TryParse` prevents the program from crashing on bad input.
- `continue` skips the rest of the loop when the input is not a valid number.
- `attempts` counts valid guesses, and the full app reports `Too high`, `Too low`, or `Correct`.

## Project Files

- `Program.cs`: the full guessing game and attempt counter.
- `Prompt09-GuessTheNumber.csproj`: the `.NET 10` console project file.

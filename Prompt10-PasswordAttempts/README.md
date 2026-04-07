# Prompt 10: Password Attempts

## Project Content

This console app asks the user for a password and allows a maximum of `3` attempts.

## Main Code Snippet

```csharp
const string correctPassword = "CSharp123";
int attempts = 0;
bool accessGranted = false;

while (attempts < 3 && !accessGranted)
{
    attempts++;
}
```

## Code Snippet Explanation

- `correctPassword` stores the expected answer.
- `attempts < 3` limits the loop to three tries.
- `!accessGranted` stops the loop early when the password is correct.
- The full app prints `Access granted` on success or `Access denied` after the final failed attempt.

## Project Files

- `Program.cs`: the password check and attempt handling logic.
- `Prompt10-PasswordAttempts.csproj`: the `.NET 10` console project file.

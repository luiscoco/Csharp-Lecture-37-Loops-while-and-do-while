# Prompt 20: Socratic Mode

## Project Content

This folder contains a reusable Socratic teaching prompt for learning `while` and `do-while` loops one question at a time.

## Ready-to-Use Prompt

```text
Teach me C# while and do-while loops using the Socratic method.
Ask one question at a time.
Wait for my answer before continuing.
Guide me progressively from simple ideas to harder ones, and use short hints instead of giving the answer too quickly.
Focus on conditions, execution flow, and choosing between while and do-while.
```

## Example Code Snippet for Discussion

```csharp
int counter = 0;

do
{
    Console.WriteLine(counter);
    counter++;
}
while (counter < 3);
```

## Code Snippet Explanation

- This snippet is useful in Socratic teaching because it raises an important question: why does the loop run before the condition is checked?
- A tutor can ask the learner to trace the values `0`, `1`, and `2`.
- The tutor can then compare this with a `while` loop that checks its condition first.

## Suggested Question Path

1. What does a loop do?
2. When does a `while` loop stop?
3. Why can `do-while` run once even if the condition is false later?
4. Which loop fits a menu better, and why?
5. How can a missing counter update create an infinite loop?

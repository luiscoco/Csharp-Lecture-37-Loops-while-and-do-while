# Prompt 19: Interactive Coach Mode

## Project Content

This folder contains a reusable prompt you can paste into Codex or ChatGPT to turn it into a step-by-step loop practice coach.

## Ready-to-Use Prompt

```text
Act as my C# practice coach for while and do-while loops.
Give me one exercise at a time.
After I answer, evaluate my answer, explain mistakes clearly, and then give me a slightly harder exercise.
Keep the exercises focused on loop conditions, counters, input validation, menu loops, break usage, and infinite loop risks.
```

## Example Code Snippet the Coach Could Review

```csharp
int counter = 1;

while (counter <= 5)
{
    Console.WriteLine(counter);
    counter++;
}
```

## Code Snippet Explanation

- This is a good first exercise because it shows the three core parts of a `while` loop: setup, condition, and update.
- A coach can ask the learner to explain why `counter++` is necessary.
- The same coach can then increase difficulty by asking for input validation, countdowns, or `do-while` menus.

## Suggested Difficulty Path

1. Basic counting with `while`
2. Counting down
3. Input validation
4. `do-while` menu loops
5. `break` and `while (true)`
6. Bug fixing and loop comparisons

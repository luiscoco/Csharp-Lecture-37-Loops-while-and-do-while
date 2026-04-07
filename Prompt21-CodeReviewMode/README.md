# Prompt 21: Code Review Mode

## Project Content

This folder contains a reusable review prompt for checking beginner C# loop code like a mentor.

## Ready-to-Use Prompt

```text
I am learning loops in C#.
When I paste code, review it like a mentor.
Focus on:
- loop correctness
- conditions
- infinite loop risks
- readability
Then provide an improved version and explain the changes clearly.
```

## Example Code Snippet to Review

```csharp
int number = 1;

while (number <= 5)
{
    Console.WriteLine(number);
}
```

## Code Snippet Explanation

- This is a strong review example because the loop condition looks correct at first glance.
- The real bug is that `number` never changes, so the loop never ends.
- A mentor-style review should point out the infinite loop risk, explain why it happens, and show the corrected version with `number++`.

## Suggested Review Checklist

- Is the loop condition correct?
- Does the loop variable change so the loop can finish?
- Is `while` or `do-while` the better fit?
- Is invalid input handled safely?
- Are the variable names and comments easy to understand?

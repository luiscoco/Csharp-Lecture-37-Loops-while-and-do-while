# Prompt 17: Loop Flow Explanation

## While Loop Flow

Example:

```csharp
int counter = 1;

while (counter <= 3)
{
    Console.WriteLine(counter);
    counter++;
}
```

Plain text flow:

```text
Start
  |
Set counter = 1
  |
Check: counter <= 3 ?
  | yes
Print counter
  |
counter++
  |
Go back to condition
  |
Check: counter <= 3 ?
  | no
End
```

Step-by-step:

1. `counter` starts at `1`.
2. Check `counter <= 3`. It is true.
3. Print `1`.
4. Increase `counter` to `2`.
5. Check again. It is still true.
6. Print `2`, then `3`.
7. When `counter` becomes `4`, the condition is false and the loop stops.

## Do-While Loop Flow

Example:

```csharp
int counter = 1;

do
{
    Console.WriteLine(counter);
    counter++;
}
while (counter <= 3);
```

Plain text flow:

```text
Start
  |
Set counter = 1
  |
Run loop body
  |
Print counter
  |
counter++
  |
Check: counter <= 3 ?
  | yes -> go back to body
  | no  -> end
```

Step-by-step:

1. `counter` starts at `1`.
2. The loop body runs immediately, so `1` is printed.
3. `counter` becomes `2`.
4. Now the condition `counter <= 3` is checked.
5. The process repeats for `2` and `3`.
6. When `counter` becomes `4`, the condition is false and the loop ends.

## Main Difference

- `while` checks the condition first.
- `do-while` runs the body first, then checks the condition.
- Because of that, `do-while` always runs at least once.

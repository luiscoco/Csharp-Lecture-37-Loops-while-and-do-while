# Prompt 16: Teach Me Loops

## 1. While Loop

Simple idea: a `while` loop repeats code while a condition stays true.

```csharp
int counter = 1;

while (counter <= 3)
{
    Console.WriteLine(counter);
    counter++;
}
```

Output:

```text
1
2
3
```

Why it works: the loop checks `counter <= 3` before every iteration. When `counter` becomes `4`, the loop stops.

Small exercise: write a `while` loop that prints `5`, `6`, and `7`.

## 2. Do-While Loop

Simple idea: a `do-while` loop runs the body first and checks the condition after that.

```csharp
int counter = 0;

do
{
    Console.WriteLine(counter);
    counter++;
}
while (counter < 3);
```

Output:

```text
0
1
2
```

Why it works: the body runs once right away, so `do-while` is useful when something should happen at least one time.

Small exercise: change the loop so it prints `2`, `3`, and `4`.

## 3. When to Use Each

Use a `while` loop when the code might not need to run at all.

```csharp
string command = "";

while (command != "exit")
{
    command = Console.ReadLine() ?? "";
}
```

Output: there is no fixed output because it depends on what the user types.

Use a `do-while` loop when the code should run at least once, such as a menu.

```csharp
string choice;

do
{
    Console.WriteLine("1. Start");
    Console.WriteLine("2. Exit");
    choice = Console.ReadLine() ?? "";
}
while (choice != "2");
```

Small exercise: decide which loop fits better for a password prompt and explain why.

## 4. Common Mistakes

Mistake 1: forgetting to change the loop variable.

```csharp
int counter = 1;

while (counter <= 3)
{
    Console.WriteLine(counter);
}
```

Output: this creates an infinite loop because `counter` never changes.

Mistake 2: using the wrong condition.

```csharp
int counter = 1;

while (counter > 3)
{
    Console.WriteLine(counter);
    counter++;
}
```

Output: nothing prints because the condition is false from the start.

Small exercise: fix both mistakes and explain what changed.

/*
Beginner-friendly loop notes:

- A while loop repeats a block of code while a condition is true.
- A do-while loop also repeats code, but it checks the condition after the body runs.
- The main difference is that a while loop can run zero times, while a do-while loop runs at least once.
- A real-world use case for a while loop is input validation, where you keep asking until the user enters valid data.
- A real-world use case for a do-while loop is a menu, where the options should appear at least one time before checking whether to continue.
*/

Console.WriteLine("while loop example:");

int whileCounter = 1;
while (whileCounter <= 3)
{
    Console.WriteLine(whileCounter);
    whileCounter++;
}

Console.WriteLine();
Console.WriteLine("do-while loop example:");

int doWhileCounter = 1;
do
{
    Console.WriteLine(doWhileCounter);
    doWhileCounter++;
}
while (doWhileCounter <= 3);

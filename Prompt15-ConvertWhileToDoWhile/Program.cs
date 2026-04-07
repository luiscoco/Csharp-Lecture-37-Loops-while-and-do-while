Console.WriteLine("While version:");
Console.WriteLine();

int whileCounter = 1;

// The condition is checked before the loop body runs.
while (whileCounter <= 3)
{
    Console.WriteLine(whileCounter);
    whileCounter++;
}

Console.WriteLine();
Console.WriteLine("Do-while version:");
Console.WriteLine();

int doWhileCounter = 1;

// The loop body runs first, then the condition is checked.
do
{
    Console.WriteLine(doWhileCounter);
    doWhileCounter++;
}
while (doWhileCounter <= 3);

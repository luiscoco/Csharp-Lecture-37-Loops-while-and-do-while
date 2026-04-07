Console.WriteLine("Comparing while and do-while:");
Console.WriteLine();

int whileValue = 5;

Console.WriteLine("1. while loop");
while (whileValue < 5)
{
    Console.WriteLine("This line will not print.");
}

Console.WriteLine("The while loop did not run because the condition was false from the start.");
Console.WriteLine();

int doWhileValue = 5;

Console.WriteLine("2. do-while loop");
do
{
    Console.WriteLine($"The do-while loop runs once with value {doWhileValue}.");
}
while (doWhileValue < 5);

Console.WriteLine("The do-while loop ran once before checking the condition.");

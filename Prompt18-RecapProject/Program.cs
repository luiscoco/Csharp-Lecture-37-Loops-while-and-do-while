Console.WriteLine("Recap lesson: while and do-while loops");
Console.WriteLine();

// Section 1: Basic while loop
Console.WriteLine("1. Basic while loop");
int basicCounter = 1;
while (basicCounter <= 3)
{
    Console.WriteLine(basicCounter);
    basicCounter++;
}

Console.WriteLine();

// Section 2: Basic do-while loop
Console.WriteLine("2. Basic do-while loop");
int doWhileCounter = 0;
do
{
    Console.WriteLine(doWhileCounter);
    doWhileCounter++;
}
while (doWhileCounter < 3);

Console.WriteLine();

// Section 3: User input loop
Console.WriteLine("3. User input loop");
Console.WriteLine("Type 'next' to move to the menu section.");
string command = string.Empty;
while (!string.Equals(command, "next", StringComparison.OrdinalIgnoreCase))
{
    Console.Write("Command: ");
    command = Console.ReadLine() ?? string.Empty;
}

Console.WriteLine();

// Section 4: Menu loop
Console.WriteLine("4. Menu loop");
string choice;
do
{
    Console.WriteLine("1. Say Hello");
    Console.WriteLine("2. Show a loop fact");
    Console.WriteLine("3. Exit menu");
    Console.Write("Choose an option: ");

    choice = Console.ReadLine() ?? string.Empty;

    switch (choice)
    {
        case "1":
            Console.WriteLine("Hello from the recap menu!");
            break;

        case "2":
            Console.WriteLine("Fact: a do-while loop runs at least once.");
            break;

        case "3":
            Console.WriteLine("Leaving the menu.");
            break;

        default:
            Console.WriteLine("Please choose 1, 2, or 3.");
            break;
    }

    Console.WriteLine();
}
while (choice != "3");

// Section 5: break usage
Console.WriteLine("5. Break usage");
Console.WriteLine("Type anything. Type 'stop' to end this section.");

while (true)
{
    Console.Write("Input: ");
    string input = Console.ReadLine() ?? string.Empty;

    if (string.Equals(input, "stop", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("break ended the loop.");
        break;
    }

    Console.WriteLine($"You entered: {input}");
}

Console.WriteLine();
Console.WriteLine("Recap complete.");

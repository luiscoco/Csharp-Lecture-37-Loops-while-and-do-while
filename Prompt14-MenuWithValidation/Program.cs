string choice;

do
{
    Console.WriteLine();
    Console.WriteLine("Simple Menu");
    Console.WriteLine("1. Show a loop tip");
    Console.WriteLine("2. Count to 3");
    Console.WriteLine("3. Exit");
    Console.Write("Choose an option: ");

    choice = Console.ReadLine() ?? string.Empty;
    Console.WriteLine();

    switch (choice)
    {
        case "1":
            Console.WriteLine("Loop tip: make sure the condition can become false.");
            break;

        case "2":
            int counter = 1;
            while (counter <= 3)
            {
                Console.WriteLine(counter);
                counter++;
            }
            break;

        case "3":
            Console.WriteLine("Exiting the program.");
            break;

        default:
            Console.WriteLine("Invalid input. Please choose 1, 2, or 3.");
            break;
    }
}
while (choice != "3");

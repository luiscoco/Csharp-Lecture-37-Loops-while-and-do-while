Console.WriteLine("Password check");
Console.WriteLine();

const string correctPassword = "CSharp123";
int attempts = 0;
bool accessGranted = false;

while (attempts < 3 && !accessGranted)
{
    attempts++;

    Console.Write($"Attempt {attempts} of 3. Enter password: ");
    string enteredPassword = Console.ReadLine() ?? string.Empty;

    if (enteredPassword == correctPassword)
    {
        Console.WriteLine("Access granted");
        accessGranted = true;
    }
    else if (attempts < 3)
    {
        Console.WriteLine("Incorrect password. Try again.");
    }
}

if (!accessGranted)
{
    Console.WriteLine("Access denied");
}

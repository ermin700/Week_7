// -----------------------------
// Example 1: User input + Parse error
System.Console.WriteLine("Enter a number:");

try
{
    // Read user input as a string
    string userInput = System.Console.ReadLine();

    // Convert the string into an integer
    int number = int.Parse(userInput);

    System.Console.WriteLine("You entered: " + number);
}
catch (System.FormatException ex)
{
    System.Console.WriteLine("Error: That was not a valid number. " + ex.Message);
}

// --------------------------------
// Example 2: Checked overflow error
checked
{
    try
    {
        int num1 = int.MaxValue;
        int num2 = int.MaxValue;

        int result = num1 + num2;

        System.Console.WriteLine("Result: " + result);
    }
    catch (System.OverflowException ex)
    {
        System.Console.WriteLine("Error: Number overflow. " + ex.Message);
    }
}

// --------------------------------
// Example 3: Null reference error
try
{
    string str = null;
    int length = str.Length;

    System.Console.WriteLine("String length: " + length);
}
catch (System.NullReferenceException ex)
{
    System.Console.WriteLine("Error: The string is null. " + ex.Message);
}

// --------------------------------
// Example 4: Index out of range error
try
{
    int[] numbers = new int[5];
    numbers[5] = 10;

    System.Console.WriteLine(numbers[5]);
}
catch (System.IndexOutOfRangeException ex)
{
    System.Console.WriteLine("Error: Index out of range. " + ex.Message);
}
// --------------------------------
// Example 5: Divide by zero error
try
{
    int num3 = 10;
    int num4 = 0;

    int result2 = num3 / num4;

    System.Console.WriteLine("Result: " + result2);
}
catch (System.DivideByZeroException ex)
{
    System.Console.WriteLine("Error: Cannot divide by zero. " + ex.Message);
}

// End of program
System.Console.WriteLine("Exiting program...");
System.Console.ReadKey();

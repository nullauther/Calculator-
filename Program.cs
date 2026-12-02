using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== MY CALCULATOR ===");

        Console.Write("Enter first number: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter second number: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("\nChoose an operation:");
        Console.WriteLine("+ Addition");
        Console.WriteLine("- Subtraction");
        Console.WriteLine("* Multiplication");
        Console.WriteLine("/ Division");

        Console.Write("Your choice: ");
        string choice = Console.ReadLine();

        double result = 0;

        switch (choice)
        {
            case "+":
                result = Addition.Calculate(num1, num2);
                break;

            case "-":
                result = Subtraction.Calculate(num1, num2);
                break;

            case "*":
                result = Multiplication.Calculate(num1, num2);
                break;

            case "/":
                result = Division.Calculate(num1, num2);
                break;

            default:
                Console.WriteLine("Invalid operation!");
                return;
        }

        Console.WriteLine("Result: " + result);
    }
}
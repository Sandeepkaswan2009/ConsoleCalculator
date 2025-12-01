using System;

namespace ConsoleCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("-------------- Simple Calculator --------------");
                Console.WriteLine("Choose an option (1-5:) ");
                Console.WriteLine("1. Add");
                Console.WriteLine("2. Subtract");
                Console.WriteLine("3. Multiply");
                Console.WriteLine("4. Divide");
                Console.WriteLine("5. Exit");

                string? choice = Console.ReadLine();

                //Exit if user chooses 5
                if (choice == "5")
                {
                    Console.WriteLine("Goodbye!");
                    break;
                }

                if (choice != "1" && choice != "2" && choice != "3" && choice != "4")
                {
                    Console.WriteLine("Invalid choise. Press any key to try agian...");
                    Console.ReadKey();
                    continue;
                }

                double firstNumber = ReadNumber("Enter first number: ");
                double secondNumber = ReadNumber("Enter second number: ");

                double result;

                switch (choice)
                {
                    case "1":
                        result = firstNumber + secondNumber;
                        Console.WriteLine($"Result: {result}");
                        break;
                    case "2":
                        result = firstNumber - secondNumber;
                        Console.WriteLine($"Result: {result}");
                        break;
                    case "3":
                        result = firstNumber * secondNumber;
                        Console.WriteLine($"Result: {result}");
                        break;
                    case "4":
                        if (secondNumber == 0)
                        {
                            Console.WriteLine("Error: Division by zero is not allowed.");
                        }
                        else
                        {
                            result = firstNumber / secondNumber;
                            Console.WriteLine($"Result: {result}");
                        }
                        break;
                }
                Console.WriteLine();
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }

        static double ReadNumber(string prompt)
        {
            double number;
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out number))
                {
                    return number;
                }
                Console.WriteLine("Invalid input. Please enter a valid number.");
            }
        }
    }
}
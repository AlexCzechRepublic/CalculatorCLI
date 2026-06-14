using System;

namespace CalculatorCLI
{
    // ==========================================
    // 1. CLASS: CALCULATOR LOGIC
    // ==========================================
    public class Calculator
    {
        public double? Memory { get; private set; } = null;

        public double Calculate(double num1, double num2, string op)
        {
            double result = op switch
            {
                "+" => num1 + num2,
                "-" => num1 - num2,
                "*" => num1 * num2,
                "/" => num2 != 0 ? num1 / num2 : throw new DivideByZeroException("Cannot divide by zero!"),
                "**" => Math.Pow(num1, num2),
                _ => throw new InvalidOperationException("Unknown operation")
            };

            //Uložení výsledku do paměti
            Memory = result;
            return result;
        }

        public void ClearMemory() => Memory = null;
    }

    // ==========================================
    // 2. CLASS: USER INTERFACE (UI) WITH COLORS
    // ==========================================
    public class UserInterface
    {
        public void DisplayWelcome()
        {
            Console.ForegroundColor = ConsoleColor.Cyan; //Azurová pro uvítání
            Console.WriteLine("====================================");
            Console.WriteLine("   Welcome to OOP CLI Calculator    ");
            Console.WriteLine("====================================");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkYellow; //Tmavě žlutá pro tipy
            Console.WriteLine("Tip: Enter 'p' as a number to use the previous result.");
            Console.WriteLine("Type 'exit' as an operation to quit.\n");
            Console.ResetColor();
        }

        public string ReadOperation()
        {
            while (true)
            {
                Console.Write("Choose operation (+, -, *, /, ** for power) or 'exit': ");
                string? input = Console.ReadLine()?.Trim().ToLower();

                if (input == "exit" || input == "+" || input == "-" || input == "*" || input == "/" || input == "**")
                {
                    return input;
                }

                DisplayError("Invalid operation. Please try again.");
            }
        }

        public double ReadNumber(string prompt, double? previousResult)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim().ToLower();

                if (input == "p")
                {
                    if (previousResult.HasValue)
                    {
                        return previousResult.Value;
                    }
                    DisplayError("Memory is currently empty. Enter a valid number.");
                    continue;
                }

                if (double.TryParse(input, out double number))
                {
                    return number;
                }

                DisplayError("That is not a valid number. Please try again.");
            }
        }

        public void DisplayResult(double num1, double num2, string op, double result)
        {
            Console.WriteLine(new string('-', 36));

            //Zelená barva pro úspěšný výsledek
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Result: {num1} {op} {num2} = {result}");
            Console.ResetColor();

            Console.WriteLine(new string('-', 36));
        }

        public void DisplayError(string message)
        {
            //Červená barva pro chyby
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"❌ Error: {message}");
            Console.ResetColor();
        }

        public void DisplayMemoryStatus(double? memory)
        {
            if (memory.HasValue)
            {
                //Žlutá barva pro informaci o paměti
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($" (Stored in memory: {memory.Value})");
                Console.ResetColor();
            }
        }
    }

    // ==========================================
    // 3. CLASS: MAIN PROGRAM ENTRY POINT
    // ==========================================
    class Program
    {
        static void Main(string[] args)
        {
            //Inicializace objektů tříd
            Calculator calculator = new Calculator();
            UserInterface ui = new UserInterface();

            ui.DisplayWelcome();

            while (true)
            {
                //1. Načtení operace
                string op = ui.ReadOperation();
                if (op == "exit")
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("Thank you for using the calculator. Goodbye!");
                    Console.ResetColor();
                    break;
                }

                //2. Načtení čísel
                ui.DisplayMemoryStatus(calculator.Memory);
                double num1 = ui.ReadNumber("Enter 1st number (or 'p'): ", calculator.Memory);
                double num2 = ui.ReadNumber("Enter 2nd number (or 'p'): ", calculator.Memory);

                //3. Výpočet a ošetření chyb
                try
                {
                    double result = calculator.Calculate(num1, num2, op);
                    ui.DisplayResult(num1, num2, op, result);
                }
                catch (DivideByZeroException ex)
                {
                    ui.DisplayError(ex.Message);
                }
                catch (Exception ex)
                {
                    ui.DisplayError($"Unexpected error: {ex.Message}");
                }
            }
        }
    }
}
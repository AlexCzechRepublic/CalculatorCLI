# Object-Oriented CLI Calculator

A command-line interface (CLI) calculator built in C# using Object-Oriented Programming (OOP) principles. The project focuses on clean code structure, separation of concerns, defensive programming, and readable terminal output using colors.

## Features

* **Core Math Operations:** Supports addition (`+`), subtraction (`-`), multiplication (`*`), division (`/`), and exponentiation (`**`).
* **Result Memory:** Stores the last successful result. You can reuse it in the next calculation by typing `p` instead of a number.
* **Defensive Design:** Input validation prevents crashes on invalid inputs or division by zero.
* **Colored UI:** Uses terminal coloring (Green for results, Red for errors, Cyan/Yellow for system messages) to improve readability.
* **Standard Main Entry Point:** Built using the traditional explicit `Program` and `Main` architecture without top-level statements.

## Architecture and Clean Code

The project follows the Separation of Concerns (SoC) principle, splitting the application into three independent layers:

1.  **`Calculator` (Business Logic):** Handles mathematical operations and state management (memory). It is entirely decoupled from the console environment, meaning it can be reused in a Web or Mobile application without modification.
2.  **`UserInterface` (Presentation Layer):** Manages user inputs, data validation, and colored terminal rendering.
3.  **`Program` (Application Root):** The entry point that orchestrates the workflow by connecting the logic layer with the UI.

Key C# features used:
* **Switch Expressions:** For concise operation branching.
* **Nullable Types (`double?`):** For handling empty states in the calculator memory safely.
* **Encapsulation:** The memory property uses `private set` to prevent unauthorized external modifications.

## Getting Started

### Prerequisites
* .NET SDK (version 6.0 or newer recommended)

### Running the Application
1. Clone this repository:
   ```bash
   git clone [https://github.com/AlexCzechRepublic/CalculatorCLI.git](https://github.com/AlexCzechRepublic/CalculatorCLI.git)

2. Navigate into the project folder:
   cd CalculatorCLI

3. Run the application:
   dotnet run

### Usage Example
====================================
   Welcome to OOP CLI Calculator    
====================================
Tip: Enter 'p' as a number to use the previous result.
Type 'exit' as an operation to quit.

Choose operation (+, -, *, /, ** for power) or 'exit': +
Enter 1st number (or 'p'): 10
Enter 2nd number (or 'p'): 5
------------------------------------
➔ Result: 10 + 5 = 15
------------------------------------

Choose operation (+, -, *, /, ** for power) or 'exit': *
 (Stored in memory: 15)
Enter 1st number (or 'p'): p
Enter 2nd number (or 'p'): 3
------------------------------------
➔ Result: 15 * 3 = 45
------------------------------------

### License
This project is open-source and available under the MIT License.
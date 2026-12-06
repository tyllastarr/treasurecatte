namespace TreasureCatte;

using System.Collections.ObjectModel;

class Program // Main class
{
    // Variables
    static NumberMatrix matrix = new NumberMatrix(); // Matrix of all the possibly numbers
    static int numClues = 0; // Number of clues used
    static int maxClues = 6; // Maximum number of clues
    static string[] clueList = new string[7]; // List of clues
    static readonly ReadOnlyCollection<int> numFor100 = new ReadOnlyCollection<int>(new[] { 1, 3, 7, 15, 31, 63, 127 }); // List of maximum numbers for 100% completion, based on remaining clues
    static UiElement currentClues = new UiElement(6, 59, "CURRENT CLUES"); // UI element for the current clues, including height, width, and title
    static UiElement possibleNumbers = new UiElement(9, 31, "POSSIBLE NUMBERS"); // UI element for possible numbers, including height, width, and title
    static UiElement controls = new UiElement(9, 40, "CONTROLS"); // UI element for controls, including height, width, and title
    static UiElement percentDone = new UiElement(1, 13, "% TO OPEN"); // UI element for percent to open, including height, width, and title
    static UiElement attempts = new UiElement(1, 13, "ATTEMPTS"); // UI element for number of attempts needed, including height, width, and title
    static bool exit = false; // Should the program exit?
    static char inputChar; // Character input from keyboard
    static bool validInput; // Is the input valid?
    static int inputInt; // Integer input from keyboard


    static void Odd(int digitPlace) // One of the two digits is odd
    {
        try
        {
            if (clueList[maxClues - 1] == "") // Do we have a clue remaining?  If so, process the command
            {
                switch (digitPlace) // Which digit is it?
                {
                    case 1: // First digit
                        for (int i = 10; i <= 99; i++) // Go through all numbers
                        {
                            if (((i / 10) % 10) % 2 == 0) // Is first digit odd?
                            {
                                matrix.SetPossible(i, false); // If so, mark false
                            }
                        }
                        AddClue("The first digit is odd."); // Add the clue
                        break;
                    case 2: // Second digit
                        for (int i = 10; i <= 99; i++) // Go through all numbers
                        {
                            if ((i % 10) % 2 == 0) // Is second digit odd?
                            {
                                matrix.SetPossible(i, false); // If so, mark false
                            }
                        }
                        AddClue("The second digit is odd."); // Add the clue
                        break;
                    default: // Error
                        throw new ArgumentOutOfRangeException("Error: Invalid digit placement.");
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }


    static void Even(int digitPlace) // One of the two digits is even
    {
        try
        {
            if (clueList[maxClues - 1] == "") // Do we have a clue remaining?  If so, process the command
            {
                switch (digitPlace) // Which digit is it?
                {
                    case 1: // First digit
                        for (int i = 10; i <= 99; i++) // Go through all numbers
                        {
                            if (((i / 10) % 10) % 2 == 1) // Is first digit even?
                            {
                                matrix.SetPossible(i, false); // If so, mark false
                            }
                        }
                        AddClue("The first digit is even."); // Add the clue
                        break;
                    case 2: // Second digit
                        for (int i = 10; i <= 99; i++) // Go through all numbers
                        {
                            if ((i % 10) % 2 == 1) // Is second digit even?
                            {
                                matrix.SetPossible(i, false); // If so, mark false
                            }
                        }
                        AddClue("The second digit is even."); // Add the clue
                        break;
                    default: // Error
                        throw new ArgumentOutOfRangeException("Error: Invalid digit placement.");
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    static void BetweenNumbers(int lowerBound, int upperBound) // The combination is between two numbers
    {
        try
        {
            if (clueList[maxClues - 1] == "") // Do we have a clue remaining?  If so, process the command
            {
                if (lowerBound < 10 || lowerBound > 99) // Check to see if lower bound is out of range
                {
                    throw new ArgumentOutOfRangeException("Error: Lower bound must be between 10 and 99.");
                }
                if (upperBound < 10 || upperBound > 99) // Check to see if upper bound is out of range
                {
                    throw new ArgumentOutOfRangeException("Error: Upper bound must be between 10 and 99.");
                }

                for (int i = 10; i <= 99; i++) // Go through all numbers
                {
                    if (i <= lowerBound) // Is it less than or equal to the lower bound?
                    {
                        matrix.SetPossible(i, false); // If so, mark false
                    }
                    if (i >= upperBound) // Is it greater than or equal to the upper bound?
                    {
                        matrix.SetPossible(i, false); // If so, mark false
                    }
                }

                AddClue("The combination is greater than " + lowerBound + " and less than " + upperBound + "."); // Add the range clue
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    static void OneDigitIsNumber(int target) // One of the digits is a specific number
    {
        try
        {
            if (clueList[maxClues - 1] == "") // Do we have a clue remaining?  If so, process the command
            {
                if (target < 0 || target > 9) // Out of range
                {
                    throw new ArgumentOutOfRangeException("Error: Target number must be between 0 and 9.");
                }

                for (int i = 10; i <= 99; i++) // Go through all numbers
                {
                    if (((i / 10) % 10) != target && (i % 10) != target) // Is neither digit equal to the target?
                    {
                        matrix.SetPossible(i, false); // If so, mark false
                    }
                }

                AddClue("One of the two digits is " + target + "."); // Add the target-digit clue
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
    static void ThreeNumberSequence(int digitPlace, int target) // One of the digits is part of a three number sequence
    {
        try
        {
            if (clueList[maxClues - 1] == "") // Do we have a clue remaining?  If so, process the command
            {
                if (target < 0 || target > 7) // Out of range
                {
                    throw new ArgumentOutOfRangeException("Error: Target number must be between 0 and 7.");
                }

                switch (digitPlace) // Which digit is it?
                {
                    case 1: // First digit
                        for (int i = 10; i <= 99; i++) // Go through all numbers
                        {
                            if (((i / 10) % 10) != target && ((i / 10) % 10) != target + 1 && ((i / 10) % 10) != target + 2) // Is first digit part of the sequence?
                            {
                                matrix.SetPossible(i, false); // If not, mark false
                            }
                        }
                        AddClue("The first digit is " + target + ", " + (target + 1) + ", or " + (target + 2) + "."); // Add the first-digit sequence clue
                        break;
                    case 2: // Second digit
                        for (int i = 10; i <= 99; i++) // Go through all numbers
                        {
                            if ((i % 10) != target && (i % 10) != target + 1 && (i % 10) != target + 2) // Is second digit part of the sequence?
                            {
                                matrix.SetPossible(i, false); // If not, mark false
                            }
                        }
                        AddClue("The second digit is " + target + ", " + (target + 1) + ", or " + (target + 2) + "."); // Add the second-digit sequence clue
                        break;
                    default:
                        throw new ArgumentOutOfRangeException("Error: Invalid digit placement.");
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    static void GuessResult(int direction, int guess) // The result of a guess, either greater than or less than
    {
        try
        {
            if (direction != 0 && numClues >= maxClues)
            {
                return;
            }

            switch(direction) // Positive means greater than, negative means less than.  Zero should return an error.
            {
                case 0: // Error
                    throw new ArgumentOutOfRangeException("Error: Direction value cannot be zero.");
                case int i when i > 0: // Greater than
                    for (int j = 10; j <= 99; j++) // Go through all numbers
                    {
                        if(j <= guess) // Is the number less than or equal to the guess?
                        {
                            matrix.SetPossible(j, false); // If so, mark false
                        }
                    }
                    AddClue("The combination is greater than " + guess + "."); // Add the greater-than clue
                    break;
                case int i when i < 0: // Less than
                    for (int j = 10; j <= 99; j++) // Go through all numbers
                    {
                        if (j >= guess) // Is the number greater than or equal to the guess?
                        {
                            matrix.SetPossible(j, false); // If so, mark false
                        }
                    }
                    AddClue("The combination is less than " + guess + "."); // Add the less-than clue
                    break;
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    static int FindMedian() // Find the middle possible combination
    {
        int numTrue = 0; // Count possible combinations

        for (int i = 10; i <= 99; i++) // Go through all two-digit combinations
        {
            if (matrix.GetPossible(i) == true) // Is this combination still possible?
            {
                numTrue++;
            }
        }

        int[] trueItems = new int[numTrue]; // Store possible combinations
        int index = 0; // Track the next array position

        for (int i = 10; i <= 99; i++) // Go through all two-digit combinations
        {
            if (matrix.GetPossible(i) == true) // Is this combination still possible?
            {
                trueItems[index] = i;
                index++;
            }
        }

        Array.Sort(trueItems); // Sort possible combinations numerically
        int size = trueItems.Length; // Get the number of possibilities
        int mid = size / 2; // Find the middle array position

        if (size % 2 != 0) // Is there an odd number of possibilities?
        {
            return trueItems[mid]; // Use the exact middle value
        }
        else
        {
            return trueItems[mid - 1]; // Use the lower of the two middle values
        }
    }

    static int FindDigitPlace() // Prompt for which digit is affected
    {
        do
        {
            ResetPromptArea(); // Clear the prompt area
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(38, 20);
            Console.Write("First or second digit?"); // Ask for the digit position

            switch (Console.ReadKey(true).KeyChar) // Read a digit key without echoing it
            {
                case '1': // First digit
                    validInput = true;
                    inputInt = 1;
                    break;
                case '2': // Second digit
                    validInput = true;
                    inputInt = 2;
                    break;
                default: // Invalid selection
                    validInput = false;
                    break;
            }
        } while (validInput == false); // Repeat until a digit position is selected

        return inputInt;
    }
    static int FindTargetDigit(int maxTarget = 9, string prompt = "Which digit?") // Prompt for a digit within a limit
    {
        validInput = false; // Require a valid numeric digit

        do
        {
            ResetPromptArea(); // Clear the prompt area
            Console.BackgroundColor = ConsoleColor.Black; // Use a normal black background
            Console.ForegroundColor = ConsoleColor.White; // Use white text
            Console.SetCursorPosition(38, 20); // Position the prompt
            Console.Write(prompt); // Display the supplied prompt

            switch (Console.ReadKey(true).KeyChar) // Read a digit key without echoing it
            {
                case '0':
                    inputInt = 0;
                    break;
                case '1':
                    inputInt = 1;
                    break;
                case '2':
                    inputInt = 2;
                    break;
                case '3':
                    inputInt = 3;
                    break;
                case '4':
                    inputInt = 4;
                    break;
                case '5':
                    inputInt = 5;
                    break;
                case '6':
                    inputInt = 6;
                    break;
                case '7':
                    inputInt = 7;
                    break;
                case '8':
                    inputInt = 8;
                    break;
                case '9':
                    inputInt = 9;
                    break;
                default:
                    inputInt = -1; // Error value
                    break;
            }

            if(inputInt <= maxTarget && inputInt >= 0) // Is the digit within the allowed range?
            {
                validInput = true;
            }

        } while (validInput == false); // Repeat until a valid digit is entered

        return inputInt; // Return the selected digit
    }

    static int InputNumber(string prompt = "Please enter the number: ") // Prompt for a two-digit number
    {
        string inputStr; // Raw text entered by the user
        int inputInt; // Parsed number

        validInput = false; // Require a valid number

        do
        {
            ResetPromptArea(); // Clear the prompt area
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(38, 20);
            Console.Write(prompt); // Display the supplied prompt
            inputStr = Console.ReadLine(); // Read the number as text

            if(int.TryParse(inputStr, out inputInt)) // Can the text be parsed as an integer?
            {
                if(inputInt >= 10 && inputInt <= 99) // Is it a valid two-digit number?
                {
                    validInput = true;
                } 
            }

        } while (validInput == false); // Repeat until a valid number is entered

        return inputInt; // Return the entered number
    }

    static int InputDirection(string prompt = "Please enter the direction (L/G) ") // Prompt for less-than or greater-than
    {
        do
        {
            ResetPromptArea(); // Clear the prompt area
            Console.BackgroundColor = ConsoleColor.Black; // Use a normal black background
            Console.ForegroundColor = ConsoleColor.White; // Use white text
            Console.SetCursorPosition(38, 20); // Position the prompt
            Console.Write(prompt); // Display the supplied prompt

            switch (Console.ReadKey(true).KeyChar) // Read the direction key without echoing it
            {
                case 'L' or 'l': // Less than
                    return -1;
                case 'G' or 'g': // Greater than
                    return 1;
            }
        } while (true);
    }

    static int FindPercentDone() // Estimate progress toward solving the combination
    {
        int count = 0; // Count possible combinations

        for(int i = 10; i <= 99; i++) // Go through all two-digit combinations
        {
            if(matrix.GetPossible(i) == true) // Is this combination still possible?
            {
                count++;
            }
        }

        int attemptsRemaining = maxClues - numClues; // Get the number of clues remaining
        if (attemptsRemaining <= 0) // Are there no clues remaining?
        {
            return 0;
        }

        double percent = (double)numFor100[attemptsRemaining - 1] / count; // Estimate completion percentage

        if (percent < 1) // Is the percentage below 100%?
        {
            return (int)(percent * 100);
        } else
        {
            return 100; // Cap the displayed percentage at 100%
        }
    }

    static int FindNumAttempts() // Calculate attempts remaining
    {
        return maxClues - numClues;
    }

    static void AddClue(string newClue) // Store a clue and increment the clue count
    {
        if (numClues >= 0 && numClues < maxClues) // Is there room for another clue?
        {
            clueList[numClues] = newClue; // Store the clue
            numClues++;
        }
    }

    static void ResetMatrix() // Restore all combinations and configure the attempt limit
    {
        for (int i = 10; i < 100; i++) // Go through all two-digit combinations
        {
            matrix.SetPossible(i, true); // Make every combination possible
        }

        for(int i = 0; i < clueList.Length; i++) // Clear every clue slot
        {
            clueList[i] = "";
        }

        numClues = 0; // Reset the clue count
        maxClues = FindTargetDigit(7, "How many attempts allowed? "); // Prompt for the attempt limit
    }

    static void ResetPromptArea() // Clear the prompt area
    {
        Console.SetCursorPosition(38, 20); // Position the cursor over the prompt
        Console.Write("                                         "); // Replace prompt text with spaces
    }

    static void DrawUiElement(UiElement element, int left, int top) // Draw one bordered UI element
    {
        int currentTop; // Track the current row
        int index; // Track the current UI line

        Console.SetCursorPosition(left, top); // Move to the element's top-left position
        Console.Write(element.FullElement[0]); // Draw the top border

        currentTop = top + 1; // Start below the top border

        for(index = 1; index < element.FullElement.Length; index++) // Draw each remaining line
        {
            Console.SetCursorPosition(left, currentTop);
            Console.Write(element.FullElement[index]);
            currentTop++;
        }
    }

    static void DrawNumbers() // Draw the number matrix with possible and excluded values
    {
        int median = FindMedian(); // Highlight the median possible combination

        for(int i = 10; i <= 99; i++) // Go through all two-digit combinations
        {
            if(i == median) // Highlight the median possible combination
            {
                Console.BackgroundColor = ConsoleColor.Yellow;
                Console.ForegroundColor = ConsoleColor.Black;
            } else if(matrix.GetPossible(i) == false) // Hide combinations eliminated by clues
            {
                Console.BackgroundColor = ConsoleColor.Black;
                Console.ForegroundColor = ConsoleColor.Black;
            } else // Draw a still-possible combination
            {
                Console.BackgroundColor = ConsoleColor.Black;
                Console.ForegroundColor = ConsoleColor.White;
            }

            Console.SetCursorPosition(matrix.GetLeft(i), matrix.GetTop(i)); // Move to this number's grid position

            Console.Write(i); // Draw the number
        }
    }

    static void DrawClues() // Draw the active clues in the left panel
    {
        if (string.IsNullOrEmpty(clueList[0])) // No clues
        {
            return;
        }

        int position = 1; // Start at the first clue row

        do
        {
            Console.SetCursorPosition(2, position + 1); // Position the clue row
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(position + ": " + clueList[position - 1]); // Draw the numbered clue
            position++;
        } while (position <= clueList.Length && !string.IsNullOrEmpty(clueList[position - 1]));
    }

    static void DrawControls() // Draw the keyboard command list
    {
        Console.BackgroundColor = ConsoleColor.Black;
        Console.ForegroundColor = ConsoleColor.White;
        Console.SetCursorPosition(38, 12); // Position the odd-number command
        Console.Write("O: Odd Number");
        Console.SetCursorPosition(38, 13);
        Console.Write("E: Even Number");
        Console.SetCursorPosition(38, 14);
        Console.Write("B: Between Two Numbers");
        Console.SetCursorPosition(38, 15);
        Console.Write("D: One Digit is a Number");
        Console.SetCursorPosition(38, 16);
        Console.Write("T: Three Number Sequence");
        Console.SetCursorPosition(38, 17);
        Console.Write("G: Guess Result");
        Console.SetCursorPosition(38, 18);
        Console.Write("R: Reset");
        Console.SetCursorPosition(38, 19);
        Console.Write("X: Exit");
    }

    static void DrawPercentDone() // Draw the progress percentage
    {
        Console.BackgroundColor = ConsoleColor.Black;
        Console.ForegroundColor = ConsoleColor.White;
        Console.SetCursorPosition(69, 9);
        Console.Write(FindPercentDone() + "%");
    }

    static void DrawAttempts() // Draw the attempts remaining
    {
        Console.BackgroundColor = ConsoleColor.Black;
        Console.ForegroundColor = ConsoleColor.White;
        Console.SetCursorPosition(67, 6);
        Console.Write(FindNumAttempts() + " LEFT");
    }

    static void DrawUi() // Draw the complete console interface
    {
        Console.BackgroundColor = ConsoleColor.Black;
        Console.ForegroundColor = ConsoleColor.White;
        DrawUiElement(currentClues, 1, 1);
        DrawUiElement(possibleNumbers, 1, 10);
        DrawUiElement(controls, 37, 11);
        DrawUiElement(percentDone, 63, 8);
        DrawUiElement(attempts, 63, 5);
        DrawNumbers();
        DrawClues();
        DrawControls();
        DrawPercentDone();
        DrawAttempts();
        Console.SetCursorPosition(66, 2);
        Console.Write("Treasure");
        Console.SetCursorPosition(70, 3);
        Console.Write("Catte");
        Console.SetCursorPosition(3, 22);
        Console.Write("Created by Tyll'a");
    }

    static void Main(string[] args) // Run the program loop
    {
        DrawUi(); // Draw the initial interface
        ResetMatrix(); // Initialize the matrix and prompt for the attempt limit
        do
        {
            DrawUi(); // Redraw the interface after each action

            inputChar = Char.ToUpper(Console.ReadKey(true).KeyChar); // Read and normalize the command

            switch (inputChar) // Dispatch the selected command
            {
                case 'X': // Exit
                    exit = true;
                    break;

                case 'R': // Reset
                    ResetMatrix();
                    break;

                case 'O': // Odd number
                    Odd(FindDigitPlace());
                    break;

                case 'E': // Even number
                    Even(FindDigitPlace());
                    break;

                case 'B': // Between two numbers
                    BetweenNumbers(InputNumber("Please enter lower bound:"), InputNumber("Please enter upper bound:"));
                    break;

                case 'D': // One digit is a number
                    OneDigitIsNumber(FindTargetDigit(9));
                    break;

                case 'T': // Three number sequence
                    ThreeNumberSequence(FindDigitPlace(), FindTargetDigit(7));
                    break;

                case 'G': // Guess result
                    GuessResult(InputDirection("Which direction?  (L)ess or (G)reater "), InputNumber("Please enter the number guessed: "));
                    break;

                default: // Ignore unrecognized commands
                    break;

            }

        } while (exit == false); // Continue until the exit command is selected
    }
}
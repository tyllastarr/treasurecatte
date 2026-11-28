namespace TreasureCatte;

class NumberMatrix // Class for the matrix of possible numbers
{
    // Variables
    private Dictionary<int, PossibleNumber> matrix; // Dictionary to hold the possible numbers, with the number as the key and a PossibleNumber object as the value
    private const int startingLeft = 3; // Starting horizontal position for the first number in the matrix
    private const int startingTop = 11; // Starting vertical position for the first number in the matrix
    private int left; // Current horizontal position
    private int top; // Current vertical position
    private int currentNumber; // Current number being processed

    // Constructors
    public NumberMatrix()
    {
        matrix = new Dictionary<int, PossibleNumber>(); // Initialize the dictionary
        top = startingTop; // Set starting vertical position

        for(int firstDigit = 1; firstDigit <= 9; firstDigit++) // Loop through the first digit of the number (1-9)
        {
            left = startingLeft; // Set starting horizontal position for each new row of numbers
            for (int secondDigit = 0; secondDigit <= 9; secondDigit++) // Loop through the second digit of the number (0-9)
            {
                currentNumber = (firstDigit * 10) + secondDigit; // Calculate the current number based on the first and second digits
                matrix[currentNumber] = new PossibleNumber(left, top); // Add the current number to the dictionary with its position
                left += 3; // Move the horizontal position for the next number in the row
            }
            top++; // Move the vertical position for the next row
        }
    }

    // Methods to get and set the properties of the PossibleNumber objects in the matrix
    public int GetLeft(int key)
    {
        return matrix[key].Left;
    }
    public int GetTop(int key)
    {
        return matrix[key].Top;
    }
    public bool GetPossible(int key)
    {
        return matrix[key].Possible;
    }
    public void SetLeft(int key, int newLeft)
    {
        matrix[key].Left = newLeft;
    }
    public void SetTop(int key, int newTop)
    {
        matrix[key].Top = newTop;
    }
    public void SetPossible(int key, bool isValid)
    {
        matrix[key].Possible = isValid;
    }
}
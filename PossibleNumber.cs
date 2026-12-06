namespace TreasureCatte;

class PossibleNumber // Class for a possible number, including position on the screen and whether it is still a valid possibility
{
    // Variables
    private bool possible; // Is it a valid possibility?
    private int left; // Horizontal position
    private int top; // Vertical position

    // Properties with get and set methods
    public bool Possible
    {
        get { return possible; }
        set { possible = value; }
    }
    public int Left
    {
        get { return left; }
        set { left = value; }
    }
    public int Top
    {
        get { return top; }
        set { top = value; }
    }

    public PossibleNumber(int newLeft, int newTop, bool isPossible = true) // Constructor given position and possiblity status
    {
        left = newLeft;
        top = newTop;
        possible = isPossible;
    }
}
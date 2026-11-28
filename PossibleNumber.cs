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

    // Constructors
    public PossibleNumber(int newLeft, int newTop, bool isPossible) // Constructor given position and possiblity status
    {
        left = newLeft;
        top = newTop;
        possible = isPossible;
    }
    public PossibleNumber(int newLeft, int newTop) : this(newLeft, newTop, true) // Constructor given position but no possiblity status
    {
        // Assume possibility is true if not given status
    }
}
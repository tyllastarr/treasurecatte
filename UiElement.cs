namespace TreasureCatte;

class UiElement // Class for a UI element, including height, width, title, and the full element as an array of strings
{
    // Variables
    private int height; // Height of UI element
    private int width; // Width of UI element
    private string title; // Title of UI element
    private string[] fullElement; // Full element as an array of strings

    // Properties with get and set methods
    public int Height
    {
        get { return height; }
        set { height = value; }
    }
    public int Width
    {
        get { return width; }
        set { width = value; }
    }
    public string Title
    {
        get { return title; }
        set { title = value.ToUpper(); } // Title must be in all uppercase
    }
    public string[] FullElement
    {
        get { return fullElement; }
        set { fullElement = value; }
    }

    // Constructors
    public UiElement(int newHeight = 1, int newWidth = 1, string newTitle = "")
    {
        height = newHeight;
        width = newWidth;
        title = newTitle.ToUpper();
        fullElement = CreateElement();
    }

    // Methods
    private string[] CreateElement() // Creates the full element as an array of strings, including borders and title
    {
        int fullHeight = height + 2; // Add top and bottom borders to height value
        string[] output = new string[fullHeight]; // Create output array

        // Title line
        if (title == "") // Title is empty, so create an unbroken line for the top border
        {
            output[0] = "┌";
            for (int i = 1; i <= width + 1; i++)
            {
                output[0] += "─";
            }
            output[0] += "┐";
        }
        else // Create top border with title
        {
            output[0] = "┌──"; // Two line elements before title starts
            output[0] += title;
            for (int i = title.Length + 2; i <= width; i++)
            {
                output[0] += "─";
            }
            output[0] += "┐";
        }

        // Content lines
        for (int i = 1; i < output.Length; i++)
        {
            output[i] = "│";

            for (int j = 1; j <= width + 1; j++)
            {
                output[i] += " ";
            }

            output[i] += "│";
        }

        // Bottom border
        output[output.Length - 1] = "└";

        for (int i = 1; i <= width + 1; i++)
        {
            output[output.Length - 1] += "─";
        }

        output[output.Length - 1] += "┘";

        return output;
    }
}
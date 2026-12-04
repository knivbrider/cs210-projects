using System.Net;

class Menu
{
    private string _header {get; set;}
    private List<string> _menuOptions;
    private string _footer;

    public Menu(List<string> menuOptions, string header = "Menu:", string footer = "Select Option:\n    > ")
    {
        _header = header;
        _menuOptions = menuOptions;
        _footer = footer;
    }

    private int MakeChoice(int maxChoices)
    {
        int response;
        while (true)
        {
            try
            {
                response = int.Parse(Console.ReadLine());
                if (response > maxChoices || response < 1)
                {
                    throw new OverflowException();
                }
                break;
            }
            catch (OverflowException)
            {
                Console.Write($"### ERROR: Please enter an int between 1 and {maxChoices} ###");
                Console.CursorTop -= 1;
                Console.Write("".PadRight(30)+"\r    > ");
            }
            catch (FormatException)
            {
                Console.Write("### ERROR: Please enter an int in numerals ('1' not 'one') ###");
                Console.CursorTop -= 1;
                Console.Write("".PadRight(30)+"\r    > ");
            }
        }
        return response;
    }

    private void DisplayMenu()
    {
        Console.WriteLine($"{_header}");
        foreach(var (index, option) in _menuOptions.Index())
        {
            Console.WriteLine($"    {index + 1}. {option}");
        }
        Console.Write($"{_footer}");        
    }

    public void OpenMenu()
    {
        DisplayMenu();
        MakeChoice(_menuOptions.Count);
    }

}
using System.ComponentModel;
using System.Net;
using System.Runtime.InteropServices.Marshalling;

class Menu
{
    protected string _header {get; set;}
    protected List<string> _menuOptions;
    protected string _footer;  

    public Menu(List<string> menuOptions, string header = "Menu:", string footer = "Select Option:")
    {
        _header = header;
        _menuOptions = menuOptions;
        _footer = $"{footer}\n    > ";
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
                Console.Write("".PadRight(Console.WindowWidth)+"\r"); //clears the next line just in case
                break;
            }
            catch (OverflowException)
            {
                Console.Write($"### ERROR: Please enter an int between 1 and {maxChoices} ###".PadRight(Console.WindowWidth));
                Console.CursorTop -= 2;
                Console.Write("".PadRight(Console.WindowWidth)+"\r    > ");
            }
            catch (FormatException)
            {
                Console.Write("### ERROR: Please enter an int in numerals ('1' not 'one') ###".PadRight(Console.WindowWidth));
                Console.CursorTop -= 2;
                Console.Write("".PadRight(Console.WindowWidth)+"\r    > ");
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

    protected virtual void ProduceOutcome(int selection) //might make this abstract going forward. Or make more usable for simple menus.
    {
        Console.WriteLine($"Selected option {selection}.");
    } 

    public void OpenMenu()
    {
        DisplayMenu();
        ProduceOutcome(MakeChoice(_menuOptions.Count));
    }

}
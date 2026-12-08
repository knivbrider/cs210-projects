using System.ComponentModel.DataAnnotations;

class ShopMenu : Menu
{
    private List<ShopItem> _inventory;

    public ShopMenu(List<ShopItem> inventory, string header = "Shop:", string footer = "Make Selection:" )
     : base(GetMenuOptions(inventory), header, footer)
    {
        _inventory = inventory;
    }

    private static List<string> GetMenuOptions(List<ShopItem> inventory)
    {
        List<string> result = new List<string>();

        foreach (ShopItem item in inventory)
        {
            if (item._quantity.HasValue)
            {
                result.Add($"{item._name} - Price: {item._price}pts - Quantity: {item._quantity}");
            }
            else
            {
                result.Add($"{item._name} - Price: {item._price}pts");
            }
        }

        result.Add("Edit Shop");
        return result;  
    }

    private void EditMenu()
    {
        Console.WriteLine("\n\n\n[Editing]\n");
    }

    private void Purchase(int item)
    {
        Console.WriteLine("\n\n\n[Purchasing]\n");
    }

    protected override void ProduceOutcome(int selection)
    {
        if (selection == _menuOptions.Count)
        {
            EditMenu();
        }
        else
        {
            Purchase(selection);
        }
    }
}
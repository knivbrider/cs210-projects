class ShopItem
{
    public string _name;
    public int _price;
    public int? _quantity;

    public ShopItem(string name, int price, int? quantity = null) // used when loading items
    {
        _name = name;
        _price = price;
        _quantity = quantity;
    }

    public ShopItem() //used when creating a new item
    {
        SetName();
        SetPrice();
        SetQuantity();
    }

    private void SetName()
    {
        Console.Write("Input item name: ");
        _name = Console.ReadLine();
    }

    private void SetPrice()
    {
        Console.Write("Input item price: ");
        _price = int.Parse(Console.ReadLine());
    }

    private void SetQuantity()
    {
        Console.Write("Input item quantity: ");
        string inputString = Console.ReadLine();
        _quantity = int.TryParse(inputString, out int parsedString) ? parsedString : null;
        // int? cant use int.parse directly, so this uses the tryParse method.
        // this works by taking the string and attemoting to parse it.
        // True = int version of string
        // False normally = 0, but we've set its output to null.
    }


}
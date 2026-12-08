using System;
using System.Runtime.CompilerServices;

class Program
{
    static void Main(string[] args)
    {
        //BaseGoal myGoal = new BaseGoal();
        //Console.WriteLine(myGoal.GetConsoleString());

        //SimpleGoal mySimple = new SimpleGoal();
        //Console.WriteLine(mySimple.GetConsoleString());
        //mySimple.MarkComplete();
        //Console.WriteLine(mySimple.GetConsoleString());
        
        //Menu myMenu = new Menu(["Apple", "Banana", "Cherry"], header:"Fruit Menu:");
        //myMenu.OpenMenu();

        ShopItem myItem = new ShopItem();
        ShopItem Icecream = new ShopItem("Icecream", 100);
        ShopItem Soda = new ShopItem("Soda", 100, 6);
        ShopMenu myShop = new ShopMenu([myItem, Icecream, Soda]);
        myShop.OpenMenu();

        
    }
}
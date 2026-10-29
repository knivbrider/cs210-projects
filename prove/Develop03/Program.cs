using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello Develop03 World!");

        Scripture myScrpiture = new Scripture("Alma", 11, 29, "And he answered, No.");
        myScrpiture.ShowScripture();
    }
}
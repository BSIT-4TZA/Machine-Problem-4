using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter your product here: ");
        string product = Console.ReadLine()!;
        Console.Write("Enter product quantity here: ");
        string quantity = Console.ReadLine()!;
        Console.Write("Enter product price here: ");
        string price = Console.ReadLine()!;
        {

            Console.WriteLine("Product: " + product);
            Console.WriteLine("Quantity: " + quantity);
            Console.WriteLine("Price: " + price);
        }
    }
}
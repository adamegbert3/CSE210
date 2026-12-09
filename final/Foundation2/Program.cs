using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello Foundation2 World!");

        Address addressBYUI = new Address("525 S Center St", "Rexburg", "ID", "USA");

        Customer customerBYUI = new Customer("BYUI", addressBYUI);

        List<Product> products = new List<Product>();
        products.Add(new Product("Air Freshener", 100, 9.99m, 2));
        products.Add(new Product("Detail Kit", 101, 5.00m, 1));

        Order orderBYUI = new Order(products, customerBYUI);

        Console.WriteLine($"Packing Label: {orderBYUI.PackingLabel()}");
        Console.WriteLine($"Shipping Label: {orderBYUI.ShippingLabel()}");
        Console.WriteLine($"Calculate Cost: {orderBYUI.CalculateCost()}");








        Address addresscarwash = new Address("450 Overland Ave", "Burley", "BC", "Canada");

        Customer customercarwash = new Customer("carwash", addresscarwash);

        List<Product> productstoo = new List<Product>();
        productstoo.Add(new Product("Air Freshener", 100, 9.99m, 2));
        productstoo.Add(new Product("Detail Kit", 101, 5.00m, 1));

        Order ordercarwash = new Order(productstoo, customercarwash);

        Console.WriteLine($"Packing Label: {ordercarwash.PackingLabel()}");
        Console.WriteLine($"Shipping Label: {ordercarwash.ShippingLabel()}");
        Console.WriteLine($"Calculate Cost: {ordercarwash.CalculateCost()}");




    }
}